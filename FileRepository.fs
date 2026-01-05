module FileRepository
 

open System.IO
open Domain
open System

let writeTransaction (accountId: System.Guid) (transaction: Transaction) =
    let dir = "accounts"
    Directory.CreateDirectory dir |> ignore

    let filePath =
        Path.Combine(dir, $"{accountId}.txt")

    let serialized =
        Transactions.serialize transaction

    printfn "filePath: %s, transactions %s" filePath serialized

    File.AppendAllLines(filePath, [ serialized ])


let private accountsDir = "accounts"

let findTransactionsOnDisk (owner: Customer) =
    Directory.CreateDirectory accountsDir |> ignore

    let files =
        Directory.GetFiles(accountsDir, "*.txt")

    let matchingFile =
        files
        |> Array.tryFind (fun f ->
            Path.GetFileNameWithoutExtension(f)
            |> Guid.TryParse
            |> fst)

    match matchingFile with
    | None ->
        Guid.NewGuid(), Seq.empty

    | Some file ->
        let accountId =
            Path.GetFileNameWithoutExtension(file)
            |> Guid.Parse

        let transactions =
            File.ReadAllLines(file)
            |> Seq.map Domain.Transactions.deserialize

        accountId, transactions
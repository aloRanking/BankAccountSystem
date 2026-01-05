open Domain

open Operations
open Auditing
open System

[<EntryPoint>]

let main argv =

    printf "Enter your name: "
    let name = Console.ReadLine()
    let owner = { Name = name }

    // let account =
    //     { AccountId = System.Guid.NewGuid()
    //       Balance = 0M
    //       Owner = owner }

    let account =
        owner
        |> FileRepository.findTransactionsOnDisk
        |> fun (accountId, transactions) ->
            loadAccount owner accountId transactions

    printfn "Current balance: %M" account.Balance
    let depositWithAudit = auditAs "deposit" combinedAudit deposit
    let withdralWithAudit = auditAs "withdraw" combinedAudit withdraw


    let consoleCommand =
        seq {
            while true do

                Console.Write "(d)eposit, (w)ithdraw or e(x)it: "
                yield Console.ReadKey().KeyChar
        }



    let getAmountConsole cmd =
        Console.Write "\nEnter amount: "
        let amount = Console.ReadLine() |> Decimal.Parse

        match cmd with
        | 'd' -> cmd, amount
        | 'w' -> cmd, amount
        | _ -> 'x', 0M

    let isValidCommand (command) =
        match command with
        | 'd' -> true
        | 'w' -> true
        | 'x' -> true
        | _ -> false

    let isStopCommand cmd = if cmd = 'x' then true else false




    let processCommand (account: Account) (cmd, amount) =
        match cmd with
        | 'd' -> depositWithAudit amount account

        | 'w' ->

            withdralWithAudit amount account



        | _ -> account



    let account =
        let commands = [ 'd'; 'd'; 'w'; 'z'; 'f'; 'd'; 'x'; 'w' ]

        consoleCommand
        |> Seq.filter isValidCommand
        |> Seq.takeWhile (not << isStopCommand)
        |> Seq.map getAmountConsole
        |> Seq.fold processCommand account

    0

//Capstone project 3
// let main argv =

//     printf "Enter your name "
//     let name = Console.ReadLine()
//     let owner = { Name = name}
//     printf "Enter opening balance: "
//     let openingBalance = System.Console.ReadLine()
//                             |> Decimal.Parse
//     let mutable account = { AccountId = System.Guid.NewGuid(); Balance = openingBalance; Owner = owner }

//     let depositWithConsoleAudit = auditAs "deposit" consoleAudit deposit
//     let withdralWithConsoleAudit = auditAs "withdraw" consoleAudit withdraw
//     let mutable running = true
//     while running do

//         printf "\nChoose action (d = deposit, w = withdraw, x = exit): "
//         let action = System.Console.ReadLine();

//         match action with
//         | "x" ->
//                 running<-false
//         | "d" ->
//                 printf "Enter amount: "
//                 let amount = Console.ReadLine() |> Decimal.Parse
//                 account <- depositWithConsoleAudit amount account

//         | "w" ->
//                 printf "Enter amount: "
//                 let amount = Console.ReadLine() |> Decimal.Parse
//                 account <- withdralWithConsoleAudit amount account


//         | _ ->
//             printfn "Unknown command"



//     0

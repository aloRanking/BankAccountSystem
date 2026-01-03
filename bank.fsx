#load "Domain.fs"
open Domain
open System
let openingAccount = { Owner = { Name = "Isaac" }; Balance = 0M; AccountId =  System.Guid.Empty }


let isValidCommand (command) =
    match command with
    | 'd' -> true
    | 'w' -> true
    | 'x' -> true
    | _ -> false

let isStopCommand cmd =
    if cmd = 'x' then true else false

let getAmount cmd =
    //printfn "Enter the amount"
    //let amount = Console.ReadLine() |> Decimal.Parse
    match cmd with 
    |'d' -> cmd,50M
    |'w' -> cmd,25M
    | _ -> 'x',0M

    //cmd,amount



let processCommand account (cmd,amount) =
    match cmd with
    |'d' -> 
        let updatedAccount = {account with Balance = account.Balance + amount }
        printfn "Balance: %M" updatedAccount.Balance
        updatedAccount
        
    |'w' -> 
        let updatedAccount = {account with Balance = account.Balance - amount }
        printfn "Balance: %M" updatedAccount.Balance
        updatedAccount
    |_ -> account
    
    

let account =
    let commands = [ 'd'; 'd'; 'w'; 'z'; 'f'; 'd'; 'x'; 'w' ]
    commands
     |> Seq.filter isValidCommand
     |> Seq.takeWhile (not << isStopCommand)
     |> Seq.map getAmount
     |> Seq.fold processCommand openingAccount



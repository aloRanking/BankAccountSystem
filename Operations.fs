module Operations
open Domain

let deposit amount account =
    { account with Balance = account.Balance + amount }


let withdraw amount account =
    if amount > account.Balance then
        printfn "Insuffient funds"
        account
    else
        { account with Balance = account.Balance - amount }


let auditAs operationName audit operation amount account =
    let updatedAccount = operation amount account

    let accepted =
        updatedAccount.Balance <> account.Balance

    let transaction =
        { Timestamp = System.DateTime.UtcNow
          Operation = operationName
          Amount = amount
          Accepted = accepted }

    audit updatedAccount transaction
    updatedAccount

let loadAccount owner accountId transactions =
    let openingAccount =
        { AccountId = accountId
          Owner = owner
          Balance = 0M }

    transactions
    |> Seq.sortBy (fun t -> t.Timestamp)
    |> Seq.fold (fun account transaction ->
        match transaction.Operation with
        | "deposit" ->
            deposit transaction.Amount account
        | "withdraw" ->
            withdraw transaction.Amount account
        | _ ->
            account
    ) openingAccount
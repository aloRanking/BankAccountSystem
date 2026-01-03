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
        audit updatedAccount  $"Account {updatedAccount.AccountId} performed operation {operationName} for ${amount}, Balance now is ${updatedAccount.Balance}"
        updatedAccount
    // else if operationName = "withdraw" then
    //     let updatedAccount = withdraw amount account
    //     audit updatedAccount $"Account {updatedAccount.AccountId} performed operation {operationName} for ${amount}, Balance now is ${updatedAccount.Balance}"
        
    // else
    //     failwith "Unknown operation"
let consoleAudit account message   =
    printfn "%s" message
   
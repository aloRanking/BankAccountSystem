module Auditing

open Domain
open FileRepository





// let consoleAudit account message   =
//     printfn "%s" message
   
   
let consoleAudit (_: Account) (transaction: Transaction) =
    let status =
            if transaction.Accepted then "ACCEPTED" else "DECLINED"

    printfn
        "[%O] %s %M (%s)"
        transaction.Timestamp
        transaction.Operation
        transaction.Amount
        status


let fileAudit account transaction = 
    writeTransaction account.AccountId transaction


let combinedAudit account transaction =
    consoleAudit account transaction
    fileAudit account transaction
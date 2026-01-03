module Auditing
open Domain



let consoleAudit account message   =
    printfn "%s" message
   
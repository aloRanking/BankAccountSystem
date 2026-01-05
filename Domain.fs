namespace Domain

type Customer ={
    Name: string
}

type Account = {
    AccountId : System.Guid
    Balance : decimal
    Owner : Customer

}

type Transaction = {
    Timestamp : System.DateTime
    Operation : string   
    Amount : decimal
    Accepted : bool
}

module Transactions =

    let serialize transaction =
        sprintf "%O***%s***%M***%b"
            transaction.Timestamp
            transaction.Operation
            transaction.Amount
            transaction.Accepted

    let deserialize (line: string) =
        let parts = line.Split("***")

        { Timestamp = System.DateTime.Parse parts.[0]
          Operation = parts.[1]
          Amount = decimal parts.[2]
          Accepted = bool.Parse parts.[3] }




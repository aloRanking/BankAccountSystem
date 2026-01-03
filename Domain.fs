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





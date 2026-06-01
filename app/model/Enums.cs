namespace SimpleEDMS.model;

public enum WorkerPosition
{
    Junior = 0,
    Senior = 1,
    TeamLead = 2,
    Manager = 3,
    Director = 4
}

public enum DocumentType
{
    Order,
    Report,
    Contract,
    Memo,
    Invoice
}

public enum DocumentStatus
{
    Draft,
    InProgress,
    Completed,
    Rejected
}

public enum DocumentFlowStatus
{
    Waiting,
    Active,
    Signed,
    Rejected
}

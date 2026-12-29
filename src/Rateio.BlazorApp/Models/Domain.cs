namespace Rateio.Models;

public sealed class AppData
{
    public int SchemaVersion { get; set; } = 1;
    public List<EventData> Events { get; set; } = [];
}

public sealed class EventData
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "Confraternização de fim de ano";
    public int DurationDays { get; set; } = 4;
    public Guid? OrganizerId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Today;
    public List<Participant> Participants { get; set; } = [];
    public List<FamilyGroup> Families { get; set; } = [];
    public List<Expense> Expenses { get; set; } = [];
    public List<Contribution> Contributions { get; set; } = [];
    public List<Settlement> Settlements { get; set; } = [];
}

public sealed class Participant
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public int Days { get; set; } = 1;
    public Guid? FamilyId { get; set; }
    public Guid? FinancialResponsibleId { get; set; }
}

public sealed class FamilyGroup
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public Guid ResponsibleId { get; set; }
}

public sealed class Expense
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Description { get; set; } = "";
    public string Supplier { get; set; } = "";
    public string Category { get; set; } = "Geral";
    public DateTime Date { get; set; } = DateTime.Today;
    public long AmountCents { get; set; }
    public Guid? PaidByParticipantId { get; set; }
    public bool PaidFromCash { get; set; }
}

public sealed class Contribution
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ParticipantId { get; set; }
    public DateTime Date { get; set; } = DateTime.Today;
    public long AmountCents { get; set; }
    public string Note { get; set; } = "Contribuição ao caixa";
}

public sealed class Settlement
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid FromParticipantId { get; set; }
    public Guid ToParticipantId { get; set; }
    public DateTime Date { get; set; } = DateTime.Today;
    public long AmountCents { get; set; }
    public string Note { get; set; } = "Acerto";
}

public sealed class BalanceLine
{
    public Guid ParticipantId { get; init; }
    public string Name { get; init; } = "";
    public long ShareCents { get; set; }
    public long CreditCents { get; set; }
    public long NetCents => CreditCents - ShareCents;
}

public sealed class TransferSuggestion
{
    public string From { get; init; } = "";
    public string To { get; init; } = "";
    public long AmountCents { get; init; }
}

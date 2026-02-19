namespace TrainingManagement.Domain.Entities;

public sealed class Training
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Url { get; set; } = string.Empty;

    public TrainingMode Mode { get; set; }

    public string Platform { get; set; } = string.Empty;

    public DateTime ExpectedStartDate { get; set; }

    public DateTime ExpectedEndDate { get; set; }

    public List<UserTraining> UserTrainings { get; set; } = new();
}


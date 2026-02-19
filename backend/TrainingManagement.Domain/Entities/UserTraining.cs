namespace TrainingManagement.Domain.Entities;

public sealed class UserTraining
{
    public Guid UserId { get; set; }
    public AppUser? User { get; set; }

    public Guid TrainingId { get; set; }
    public Training? Training { get; set; }

    public TrainingStatus Status { get; set; } = TrainingStatus.NotStarted;

    public DateTime AssignedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAtUtc { get; set; }
}


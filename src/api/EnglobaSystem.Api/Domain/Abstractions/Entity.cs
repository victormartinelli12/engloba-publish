namespace EnglobaSystem.Api.Domain.Abstractions;

public abstract class Entity
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public int ReadId { get; private set; } 
    public DateTime CreatedAt { get; protected set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; protected set; }

    public void SetUpdatedAt()
    {
        UpdatedAt = DateTime.UtcNow;
    }
}
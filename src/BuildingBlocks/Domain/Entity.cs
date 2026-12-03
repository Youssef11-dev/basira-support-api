namespace Basira.BuildingBlocks.Domain;

public abstract class Entity
{
    public Guid Id { get; protected set; }

    protected Entity(Guid id) => Id = id;

    // Required by EF Core when it loads an entity from the database.
    protected Entity() { }
}
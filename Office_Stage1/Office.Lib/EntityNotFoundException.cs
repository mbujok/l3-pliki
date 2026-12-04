namespace Office.Lib;

public sealed class EntityNotFoundException : Exception
{
    public int Entity { get; }

    public EntityNotFoundException(int entity)
        : base($"Entity {entity} was not found.")
    {
        Entity = entity;
    }
}

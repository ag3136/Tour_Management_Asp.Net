namespace Tour_Management.Domain.Exceptions;

/// <summary>
/// Exception raised when a requested domain entity does not exist.
/// </summary>
public sealed class EntityNotFoundException : Exception
{
    public EntityNotFoundException(string entityName, int id)
        : base($"{entityName} with identifier {id} was not found.")
    {
        EntityName = entityName;
        EntityId = id;
    }

    public string EntityName { get; }

    public int EntityId { get; }
}

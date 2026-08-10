using Xunit;

namespace Tour_Management.Domain.Exceptions;

public sealed class EntityNotFoundExceptionTests
{
    [Fact]
    public void Constructor_WithEntityNameAndId_SetsPropertiesAndMessage()
    {
        // Arrange & Act
        var exception = new EntityNotFoundException("Tour", 42);

        // Assert
        Assert.Equal("Tour", exception.EntityName);
        Assert.Equal(42, exception.EntityId);
        Assert.Equal("Tour with identifier 42 was not found.", exception.Message);
    }

    [Fact]
    public void Constructor_WithEmptyEntityName_StillIncludesIdentifierInMessage()
    {
        // Arrange & Act
        var exception = new EntityNotFoundException(string.Empty, -1);

        // Assert
        Assert.Equal(string.Empty, exception.EntityName);
        Assert.Equal(-1, exception.EntityId);
        Assert.Contains("-1", exception.Message);
    }
}

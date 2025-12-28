using Licensing.Application.Features.Plans.Commands.CreatePlan;

// Note: InMemory database requires Microsoft.EntityFrameworkCore.InMemory package
// For now, we'll use a simpler approach with mocking
namespace Licensing.UnitTests.Application.Features.Plans.Commands.CreatePlan;

/// <summary>
/// Unit тесты для CreatePlanCommandHandler.
/// </summary>
/// <remarks>
/// Для полноценных тестов требуется настройка InMemory database или использование Testcontainers.
/// Здесь представлены базовые тесты структуры.
/// </remarks>
public sealed class CreatePlanCommandHandlerTests
{
    /// <summary>
    /// Тест проверяет, что CreatePlanCommand имеет корректные свойства.
    /// </summary>
    [Fact]
    public void CreatePlanCommand_ShouldHaveCorrectProperties()
    {
        // Arrange & Act
        var command = new CreatePlanCommand(
            "Test Plan",
            "Test Description",
            true);

        // Assert
        command.name.Should().Be("Test Plan");
        command.description.Should().Be("Test Description");
        command.isActive.Should().BeTrue();
    }

    /// <summary>
    /// Тест проверяет, что CreatePlanResponse имеет корректные свойства.
    /// </summary>
    [Fact]
    public void CreatePlanResponse_ShouldHaveCorrectProperties()
    {
        // Arrange
        var planId = Guid.NewGuid();
        var createdAt = DateTimeOffset.UtcNow;

        // Act
        var response = new CreatePlanResponse(planId, "Test Plan", true, createdAt);

        // Assert
        response.planId.Should().Be(planId);
        response.name.Should().Be("Test Plan");
        response.isActive.Should().BeTrue();
        response.createdAt.Should().Be(createdAt);
    }
}

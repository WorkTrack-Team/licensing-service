using Licensing.Domain.Entities;
using Licensing.Domain.Enums;
using Licensing.Domain.Exceptions;
using Licensing.Domain.ValueObjects;
using WorkTrack.ServiceFoundation.Time;

namespace Licensing.UnitTests.Domain.Entities;

/// <summary>
/// Unit тесты для TenantLicense с State Pattern.
/// </summary>
public sealed class TenantLicenseTests
{
    private readonly DateTimeProvider _dateTimeProvider = new DateTimeProvider();

    /// <summary>
    /// Тест проверяет, что конструктор создает неактивную лицензию.
    /// </summary>
    [Fact]
    public void Constructor_ShouldCreateInactiveLicense()
    {
        // Arrange
        var id = Guid.NewGuid();
        var tenantId = TenantId.FromGuid(Guid.NewGuid());

        // Act
        var license = new TenantLicense(id, tenantId, _dateTimeProvider);

        // Assert
        license.Id.Should().Be(id);
        license.TenantId.Should().Be(tenantId);
        license.Status.Should().Be(LicenseStatus.Inactive);
        license.PlanId.Should().BeNull();
        license.TrialEndsAt.Should().BeNull();
        license.ExpiresAt.Should().BeNull();
    }

    /// <summary>
    /// Тест проверяет, что StartTrial переводит лицензию из Inactive в Trial.
    /// </summary>
    [Fact]
    public void StartTrial_FromInactive_ShouldTransitionToTrial()
    {
        // Arrange
        var license = CreateInactiveLicense();
        var planId = PlanId.FromGuid(Guid.NewGuid());
        var trialDays = 30;

        // Act
        license.StartTrial(planId, trialDays);

        // Assert
        license.Status.Should().Be(LicenseStatus.Trial);
        license.PlanId.Should().Be(planId);
        license.TrialEndsAt.Should().NotBeNull();
        license.TrialEndsAt!.Value.Should().BeCloseTo(
            _dateTimeProvider.UtcNow.AddDays(trialDays),
            TimeSpan.FromMinutes(1));
    }

    /// <summary>
    /// Тест проверяет, что StartTrial из Active состояния выбрасывает исключение.
    /// </summary>
    [Fact]
    public void StartTrial_FromActive_ShouldThrowException()
    {
        // Arrange
        var license = CreateActiveLicense();
        var planId = PlanId.FromGuid(Guid.NewGuid());

        // Act & Assert
        var act = () => license.StartTrial(planId, 30);
        act.Should().Throw<LicenseOperationException>()
            .WithMessage("*StartTrial*");
    }

    /// <summary>
    /// Тест проверяет, что AssignPlan переводит лицензию из Inactive в Active.
    /// </summary>
    [Fact]
    public void AssignPlan_FromInactive_ShouldTransitionToActive()
    {
        // Arrange
        var license = CreateInactiveLicense();
        var planId = PlanId.FromGuid(Guid.NewGuid());

        // Act
        license.AssignPlan(planId);

        // Assert
        license.Status.Should().Be(LicenseStatus.Active);
        license.PlanId.Should().Be(planId);
        license.TrialEndsAt.Should().BeNull();
    }

    /// <summary>
    /// Тест проверяет, что AssignPlan переводит лицензию из Trial в Active.
    /// </summary>
    [Fact]
    public void AssignPlan_FromTrial_ShouldTransitionToActive()
    {
        // Arrange
        var license = CreateTrialLicense();
        var newPlanId = PlanId.FromGuid(Guid.NewGuid());

        // Act
        license.AssignPlan(newPlanId);

        // Assert
        license.Status.Should().Be(LicenseStatus.Active);
        license.PlanId.Should().Be(newPlanId);
        license.TrialEndsAt.Should().BeNull();
    }

    /// <summary>
    /// Тест проверяет, что Suspend переводит лицензию из Active в Suspended.
    /// </summary>
    [Fact]
    public void Suspend_FromActive_ShouldTransitionToSuspended()
    {
        // Arrange
        var license = CreateActiveLicense();

        // Act
        license.Suspend();

        // Assert
        license.Status.Should().Be(LicenseStatus.Suspended);
    }

    /// <summary>
    /// Тест проверяет, что Suspend из Trial состояния выбрасывает исключение.
    /// </summary>
    [Fact]
    public void Suspend_FromTrial_ShouldThrowException()
    {
        // Arrange
        var license = CreateTrialLicense();

        // Act & Assert
        var act = () => license.Suspend();
        act.Should().Throw<LicenseOperationException>()
            .WithMessage("*Suspend*");
    }

    /// <summary>
    /// Тест проверяет, что Suspend для уже приостановленной лицензии не выбрасывает исключение.
    /// </summary>
    [Fact]
    public void Suspend_WhenAlreadySuspended_ShouldNotThrow()
    {
        // Arrange
        var license = CreateSuspendedLicense();

        // Act
        var act = () => license.Suspend();

        // Assert
        act.Should().NotThrow();
        license.Status.Should().Be(LicenseStatus.Suspended);
    }

    /// <summary>
    /// Тест проверяет, что Resume переводит лицензию из Suspended в Active.
    /// </summary>
    [Fact]
    public void Resume_FromSuspended_ShouldTransitionToActive()
    {
        // Arrange
        var license = CreateSuspendedLicense();

        // Act
        license.Resume();

        // Assert
        license.Status.Should().Be(LicenseStatus.Active);
    }

    /// <summary>
    /// Тест проверяет, что Resume из Inactive состояния выбрасывает исключение.
    /// </summary>
    [Fact]
    public void Resume_FromInactive_ShouldThrowException()
    {
        // Arrange
        var license = CreateInactiveLicense();

        // Act & Assert
        var act = () => license.Resume();
        act.Should().Throw<LicenseOperationException>()
            .WithMessage("*Resume*");
    }

    /// <summary>
    /// Тест проверяет, что CheckExpiration переводит trial лицензию в статус Expired при истечении срока.
    /// </summary>
    [Fact]
    public void CheckExpiration_WhenTrialExpired_ShouldTransitionToExpired()
    {
        // Arrange
        var license = CreateTrialLicense();

        // Устанавливаем дату окончания trial в прошлом через рефлексию
        var expiredDate = DateTimeOffset.UtcNow.AddDays(-1);
        var property = license.GetType()
            .GetProperty("TrialEndsAt", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
        property?.SetValue(license, expiredDate);

        // Act
        var isExpired = license.CheckExpiration();

        // Assert
        isExpired.Should().BeTrue();
        license.Status.Should().Be(LicenseStatus.Expired);
    }

    /// <summary>
    /// Тест проверяет, что CheckExpiration переводит лицензию в статус Expired при истечении срока.
    /// </summary>
    [Fact]
    public void CheckExpiration_WhenLicenseExpired_ShouldTransitionToExpired()
    {
        // Arrange
        var license = CreateActiveLicense();
        var expiredDate = DateTimeOffset.UtcNow.AddDays(-1);
        var property = license.GetType()
            .GetProperty("ExpiresAt", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
        property?.SetValue(license, expiredDate);

        // Act
        var isExpired = license.CheckExpiration();

        // Assert
        isExpired.Should().BeTrue();
        license.Status.Should().Be(LicenseStatus.Expired);
    }

    /// <summary>
    /// Тест проверяет, что IsActive возвращает true для активной лицензии.
    /// </summary>
    [Fact]
    public void IsActive_WhenActive_ShouldReturnTrue()
    {
        // Arrange
        var license = CreateActiveLicense();

        // Act
        var result = license.IsActive();

        // Assert
        result.Should().BeTrue();
    }

    /// <summary>
    /// Тест проверяет, что IsActive возвращает true для trial лицензии.
    /// </summary>
    [Fact]
    public void IsActive_WhenTrial_ShouldReturnTrue()
    {
        // Arrange
        var license = CreateTrialLicense();

        // Act
        var result = license.IsActive();

        // Assert
        result.Should().BeTrue();
    }

    /// <summary>
    /// Тест проверяет, что IsActive возвращает false для приостановленной лицензии.
    /// </summary>
    [Fact]
    public void IsActive_WhenSuspended_ShouldReturnFalse()
    {
        // Arrange
        var license = CreateSuspendedLicense();

        // Act
        var result = license.IsActive();

        // Assert
        result.Should().BeFalse();
    }

    private TenantLicense CreateInactiveLicense()
    {
        return new TenantLicense(Guid.NewGuid(), TenantId.FromGuid(Guid.NewGuid()), _dateTimeProvider);
    }

    private TenantLicense CreateTrialLicense()
    {
        var license = CreateInactiveLicense();
        license.StartTrial(PlanId.FromGuid(Guid.NewGuid()), 30);
        return license;
    }

    private TenantLicense CreateActiveLicense()
    {
        var license = CreateInactiveLicense();
        license.AssignPlan(PlanId.FromGuid(Guid.NewGuid()));
        return license;
    }

    private TenantLicense CreateSuspendedLicense()
    {
        var license = CreateActiveLicense();
        license.Suspend();
        return license;
    }
}

/// <summary>
/// Простая реализация IDateTimeProvider для тестов.
/// </summary>
internal sealed class DateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
    public DateTime Now => DateTime.Now;
    public DateOnly UtcToday => DateOnly.FromDateTime(DateTime.UtcNow);
}

// <copyright file="AlertTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Operations;

namespace FatturaFacile.UnitTests.Domain.Operations;

public sealed class AlertTests
{
    private static readonly DateTime Now = new(2026, 6, 1, 12, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Constructor_CreatesAnActiveInformationalGlobalAlert()
    {
        var alert = new Alert("  VAT due  ");

        Assert.Equal("VAT due", alert.Title);
        Assert.Equal(AlertSeverity.Info, alert.Severity);
        Assert.True(alert.IsActive);
        Assert.Null(alert.AlertableType);
        Assert.Null(alert.AlertableId);
        Assert.Null(alert.Message);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_BlankTitle_Throws(string? title) =>
        Assert.ThrowsAny<ArgumentException>(() => new Alert(title!));

    [Fact]
    public void Retitle_TooLongTitle_Throws()
    {
        var alert = new Alert("ok");

        alert.Retitle(" renamed ");

        Assert.Equal("renamed", alert.Title);
        Assert.Throws<ArgumentOutOfRangeException>(() => alert.Retitle(new string('t', Alert.TitleMaxLength + 1)));
    }

    [Fact]
    public void ChangeMessage_TrimsClearsAndLimits()
    {
        var alert = new Alert("ok");

        alert.ChangeMessage(" text ");
        var set = alert.Message;
        alert.ChangeMessage("  ");

        Assert.Equal("text", set);
        Assert.Null(alert.Message);
        Assert.Throws<ArgumentOutOfRangeException>(() => alert.ChangeMessage(new string('m', Alert.MessageMaxLength + 1)));
    }

    [Fact]
    public void ChangeSeverity_AcceptsOnlyKnownCodes()
    {
        var alert = new Alert("ok");

        alert.ChangeSeverity(AlertSeverity.Critical);

        Assert.Equal(AlertSeverity.Critical, alert.Severity);
        Assert.Throws<ArgumentOutOfRangeException>(() => alert.ChangeSeverity("CRITICAL"));
    }

    [Fact]
    public void AttachTo_StoresTheLaravelTypeAndDetaches()
    {
        var alert = new Alert("ok");
        var target = Guid.CreateVersion7();

        alert.AttachTo(AlertTargetTypes.Invoice, target);
        var storedType = alert.AlertableType;
        alert.AttachTo(targetAlias: null, targetId: null);

        Assert.Equal(@"App\Models\Invoice", storedType);
        Assert.Null(alert.AlertableType);
        Assert.Null(alert.AlertableId);
        Assert.Throws<ArgumentOutOfRangeException>(() => alert.AttachTo("customer", target));
    }

    [Fact]
    public void Schedule_RequiresTheEndAfterTheStart()
    {
        var alert = new Alert("ok");

        alert.Schedule(Now, Now.AddDays(1));
        alert.Schedule(startsAt: null, Now);
        alert.Schedule(Now, endsAt: null);

        Assert.Equal(Now, alert.StartsAt);
        Assert.Null(alert.EndsAt);
        var error = Assert.Throws<BusinessRuleViolationException>(() => alert.Schedule(Now, Now));
        Assert.Equal(Alert.InvalidScheduleCode, error.Code);
    }

    [Fact]
    public void IsInForce_ChecksActivationAndWindow()
    {
        var alert = new Alert("ok");
        Assert.True(alert.IsInForce(Now));

        alert.Schedule(Now, Now.AddHours(1));
        Assert.True(alert.IsInForce(Now));
        Assert.True(alert.IsInForce(Now.AddHours(1)));
        Assert.False(alert.IsInForce(Now.AddMinutes(-1)));
        Assert.False(alert.IsInForce(Now.AddHours(2)));

        alert.SetActive(isActive: false);
        Assert.False(alert.IsInForce(Now));
    }

    [Fact]
    public void AssignTenant_SetsTheTenant()
    {
        var alert = new Alert("ok");
        var tenant = Guid.CreateVersion7();

        alert.AssignTenant(tenant);

        Assert.Equal(tenant, alert.TenantId);
    }

    [Theory]
    [InlineData("info", true)]
    [InlineData("warning", true)]
    [InlineData("critical", true)]
    [InlineData("Info", false)]
    [InlineData(null, false)]
    public void Severity_IsValid(string? code, bool expected) => Assert.Equal(expected, AlertSeverity.IsValid(code));

    [Fact]
    public void TargetTypes_MapAliasesBothWays()
    {
        Assert.Equal(5, AlertTargetTypes.Aliases.Count);
        Assert.True(AlertTargetTypes.IsValid(AlertTargetTypes.SalesOrder));
        Assert.False(AlertTargetTypes.IsValid("Contact"));
        Assert.False(AlertTargetTypes.IsValid(null));
        Assert.Equal(@"App\Models\DeliveryNote", AlertTargetTypes.ToStoredType(AlertTargetTypes.DeliveryNote));
        Assert.Null(AlertTargetTypes.ToStoredType("x"));
        Assert.Null(AlertTargetTypes.ToStoredType(null));
        Assert.Equal(AlertTargetTypes.Quote, AlertTargetTypes.ToAlias(@"App\Models\Quote"));
        Assert.Null(AlertTargetTypes.ToAlias(@"App\Models\Other"));
        Assert.Null(AlertTargetTypes.ToAlias(null));
    }
}

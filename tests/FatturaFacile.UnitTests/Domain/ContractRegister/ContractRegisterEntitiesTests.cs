// <copyright file="ContractRegisterEntitiesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ContractRegister;

namespace FatturaFacile.UnitTests.Domain.ContractRegister;

public sealed class ContractRegisterEntitiesTests
{
    private static readonly DateTime Moment = new(2027, 6, 1, 9, 0, 0, DateTimeKind.Unspecified);

    private static readonly DateOnly Due = new(2027, 6, 10);

    [Fact]
    public void ANewObligation_IsOpen_WithTheDefaults()
    {
        var item = NewItem();

        Assert.Equal((ContractObligationTypes.Obligation, "Report", ContractObligationStatuses.Open, ContractObligationTypes.OwnParty, 7, true), (item.Type, item.Title, item.Status, item.ResponsibleParty, item.RemindDaysBefore, item.IsOpen));
        Assert.Null(item.RemindedAt);
        Assert.Null(item.CompletedAt);
    }

    [Fact]
    public void ANewObligation_RefusesUnknownKindsAndEmptyTitles()
    {
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => new ContractObligation("supplier", Guid.NewGuid(), "task", "x", Due));
        _ = Assert.ThrowsAny<ArgumentException>(() => new ContractObligation("supplier", Guid.NewGuid(), ContractObligationTypes.Obligation, " ", Due));
        _ = Assert.ThrowsAny<ArgumentException>(() => new ContractObligation(" ", Guid.NewGuid(), ContractObligationTypes.Obligation, "x", Due));
    }

    [Fact]
    public void Describe_SetsTheDetails_AndTheDefaultsWhenTheyAreMissing()
    {
        var owner = Guid.NewGuid();
        var detailed = NewItem();
        var plain = NewItem();

        detailed.Describe(new ContractObligationDetails("Text", ContractObligationTypes.CounterpartyParty, owner, 12.5m, "CHF", 30));
        plain.Describe(new ContractObligationDetails(null, null, null, null, null, null));

        Assert.Equal(("Text", ContractObligationTypes.CounterpartyParty, owner, 12.5m, "CHF", 30), (detailed.Description, detailed.ResponsibleParty, detailed.OwnerUserId, detailed.Amount, detailed.Currency, detailed.RemindDaysBefore));
        Assert.Equal((ContractObligationTypes.OwnParty, 7), (plain.ResponsibleParty, plain.RemindDaysBefore));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => plain.Describe(new ContractObligationDetails(null, "nobody", null, null, null, null)));
        _ = Assert.Throws<ArgumentNullException>(() => plain.Describe(null!));
    }

    [Fact]
    public void Revise_KeepsTheReminder_WhenNeitherTheDayNorTheWindowChanges()
    {
        var item = Reminded();

        item.Revise(ContractObligationTypes.Milestone, "Renamed", Due, new ContractObligationDetails("New text", null, null, 5m, "EUR", null));

        Assert.Equal((ContractObligationTypes.Milestone, "Renamed", "New text", 5m, "EUR", 7), (item.Type, item.Title, item.Description, item.Amount, item.Currency, item.RemindDaysBefore));
        Assert.NotNull(item.RemindedAt);
        Assert.Equal(ContractObligationTypes.CounterpartyParty, item.ResponsibleParty);
    }

    [Fact]
    public void Revise_ArmsTheReminderAgain_WhenTheDayOrTheWindowChanges()
    {
        var moved = Reminded();
        var widened = Reminded();

        moved.Revise(ContractObligationTypes.Obligation, "Report", Due.AddDays(1), new ContractObligationDetails(null, null, null, null, null, null));
        widened.Revise(ContractObligationTypes.Obligation, "Report", Due, new ContractObligationDetails(null, ContractObligationTypes.OwnParty, null, null, null, 14));

        Assert.Null(moved.RemindedAt);
        Assert.Null(widened.RemindedAt);
        Assert.Equal((14, ContractObligationTypes.OwnParty), (widened.RemindDaysBefore, widened.ResponsibleParty));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => moved.Revise("task", "x", Due, new ContractObligationDetails(null, null, null, null, null, null)));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => moved.Revise(ContractObligationTypes.Obligation, "x", Due, new ContractObligationDetails(null, "nobody", null, null, null, null)));
        _ = Assert.Throws<ArgumentNullException>(() => moved.Revise(ContractObligationTypes.Obligation, "x", Due, null!));
    }

    [Theory]
    [InlineData(ContractObligationStatuses.Completed)]
    [InlineData(ContractObligationStatuses.Waived)]
    public void Close_StoresTheOutcome_AndTheItemIsNoLongerOpen(string outcome)
    {
        var item = NewItem();
        var user = Guid.NewGuid();

        item.Close(outcome, Moment, user, "Done");

        Assert.Equal((outcome, (DateTime?)Moment, (Guid?)user, "Done", false), (item.Status, item.CompletedAt, item.CompletedBy, item.CompletionNote, item.IsOpen));
    }

    [Fact]
    public void Close_RefusesAnOutcomeThatIsNotAClosingState()
    {
        var item = NewItem();

        _ = Assert.Throws<ArgumentOutOfRangeException>(() => item.Close(ContractObligationStatuses.Open, Moment, null, null));
    }

    [Fact]
    public void IsOverdue_NeedsAnOpenItemPastItsDueDay()
    {
        var open = NewItem();
        var closed = NewItem();
        closed.Close(ContractObligationStatuses.Completed, Moment, null, null);

        Assert.True(open.IsOverdue(Due.AddDays(1)));
        Assert.False(open.IsOverdue(Due));
        Assert.False(open.IsOverdue(Due.AddDays(-1)));
        Assert.False(closed.IsOverdue(Due.AddDays(30)));
    }

    [Fact]
    public void TheTenantIsAssigned()
    {
        var tenant = Guid.NewGuid();
        var item = NewItem();
        var alert = NewAlert();

        item.AssignTenant(tenant);
        alert.AssignTenant(tenant);

        Assert.Equal((tenant, tenant), (item.TenantId, alert.TenantId));
    }

    [Fact]
    public void AnAlert_IsOpen_UntilItIsAcknowledged()
    {
        var alert = NewAlert();
        var user = Guid.NewGuid();

        Assert.Equal((ContractAlertStatuses.Open, false, "notice_deadline", Due), (alert.Status, alert.IsAcknowledged, alert.AlertType, alert.DueOn));
        alert.Acknowledge(user, Moment);
        alert.Acknowledge(null, Moment.AddHours(1));

        Assert.Equal((ContractAlertStatuses.Acknowledged, true, null, (DateTime?)Moment.AddHours(1)), (alert.Status, alert.IsAcknowledged, alert.AcknowledgedBy, alert.AcknowledgedAt));
    }

    [Fact]
    public void AnAlert_RefusesEmptyTexts()
    {
        _ = Assert.ThrowsAny<ArgumentException>(() => new ContractAlert(" ", Guid.NewGuid(), "notice_deadline", Due));
        _ = Assert.ThrowsAny<ArgumentException>(() => new ContractAlert("supplier", Guid.NewGuid(), " ", Due));
    }

    [Fact]
    public void TheStateLists_HoldEveryValue()
    {
        Assert.Equal(["open", "completed", "waived"], ContractObligationStatuses.All);
        Assert.Equal(["obligation", "milestone"], ContractObligationTypes.All);
        Assert.Equal(["own", "counterparty"], ContractObligationTypes.Parties);
    }

    private static ContractObligation NewItem() => new("supplier", Guid.NewGuid(), ContractObligationTypes.Obligation, "Report", Due);

    private static ContractAlert NewAlert() => new("supplier", Guid.NewGuid(), "notice_deadline", Due);

    private static ContractObligation Reminded()
    {
        var item = NewItem();
        item.Describe(new ContractObligationDetails(null, ContractObligationTypes.CounterpartyParty, null, null, null, null));
        typeof(ContractObligation).GetProperty(nameof(ContractObligation.RemindedAt))!.SetValue(item, Moment);
        return item;
    }
}

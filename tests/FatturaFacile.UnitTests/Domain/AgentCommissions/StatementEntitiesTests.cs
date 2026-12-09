// <copyright file="StatementEntitiesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.AgentCommissions;

namespace FatturaFacile.UnitTests.Domain.AgentCommissions;

public sealed class StatementEntitiesTests
{
    [Fact]
    public void AStatement_MovesThroughItsLifecycle()
    {
        var statement = NewStatement();
        var approver = Guid.CreateVersion7();
        var moment = new DateTime(2026, 6, 15, 9, 0, 0, DateTimeKind.Utc);

        Assert.Equal(StatementStatuses.Draft, statement.Status);
        statement.Approve(approver, moment);
        Assert.Equal(StatementStatuses.Approved, statement.Status);
        Assert.Equal(approver, statement.ApprovedBy);
        Assert.Equal(moment, statement.ApprovedAt);

        statement.MarkInvoiced("AF-2026-00001", new DateOnly(2026, 6, 15), JsonSerializer.SerializeToElement(new { number = "AF-2026-00001" }));
        Assert.Equal(StatementStatuses.Invoiced, statement.Status);
        Assert.Equal("AF-2026-00001", statement.SelfBillingNumber);
        Assert.Equal(new DateOnly(2026, 6, 15), statement.SelfBillingDate);
        Assert.Equal("AF-2026-00001", statement.SelfBillingPayload!.Value.GetProperty("number").GetString());

        statement.MarkPaid(moment, "WIRE-1");
        Assert.Equal(StatementStatuses.Paid, statement.Status);
        Assert.Equal(moment, statement.PaidAt);
        Assert.Equal("WIRE-1", statement.PaymentReference);

        statement.RecordDispatch("anna@agents.test", moment);
        statement.RecordDispatch("anna@agents.test", moment.AddDays(1));
        Assert.Equal(2, statement.SentCount);
        Assert.Equal(moment.AddDays(1), statement.SentAt);
        Assert.Equal("anna@agents.test", statement.SentTo);
    }

    [Fact]
    public void ADraftCanBeVoided()
    {
        var statement = NewStatement();

        statement.Void();

        Assert.Equal(StatementStatuses.Void, statement.Status);
    }

    [Fact]
    public void TheLifecycleRefusesBlankValues()
    {
        var statement = NewStatement();

        Assert.Throws<ArgumentException>(() => statement.MarkInvoiced(" ", new DateOnly(2026, 6, 15), JsonSerializer.SerializeToElement(1)));
        Assert.Throws<ArgumentException>(() => statement.RecordDispatch(" ", DateTime.UtcNow));
        Assert.Throws<ArgumentException>(() => new Statement(Guid.CreateVersion7(), " ", PeriodTypes.Custom, new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 2), "CHF"));
    }

    [Fact]
    public void AStatementLine_KeepsTheInvoiceAndTheAmountsItWasDrawnWith()
    {
        var line = new StatementLine(Guid.CreateVersion7(), Guid.CreateVersion7(), Guid.CreateVersion7(), EntryRoles.Primary, AccrualBases.Invoiced, 125.5m);

        line.SetInvoice("A-1", new DateOnly(2026, 2, 10), "Cantina Rossi");
        line.SetAmounts(1255m, 10m);

        Assert.Equal("A-1", line.InvoiceNumber);
        Assert.Equal(new DateOnly(2026, 2, 10), line.InvoiceDate);
        Assert.Equal("Cantina Rossi", line.CustomerName);
        Assert.Equal(1255m, line.BaseAmount);
        Assert.Equal(10m, line.Rate);
        Assert.Equal(125.5m, line.CommissionAmount);
        line.AssignTenant(Guid.CreateVersion7());
        Assert.NotNull(line.TenantId);
    }

    [Fact]
    public void AStatementLine_ClipsTheTextsThatAreTooLong()
    {
        var line = new StatementLine(Guid.CreateVersion7(), Guid.CreateVersion7(), Guid.CreateVersion7(), EntryRoles.Primary, AccrualBases.Invoiced, 1m);

        line.SetInvoice(new string('n', 100), null, new string('c', 300));

        Assert.Equal(StatementLine.InvoiceNumberMaxLength, line.InvoiceNumber!.Length);
        Assert.Equal(StatementLine.CustomerNameMaxLength, line.CustomerName!.Length);
        Assert.Null(line.InvoiceDate);
        Assert.Throws<ArgumentException>(() => new StatementLine(Guid.CreateVersion7(), Guid.CreateVersion7(), Guid.CreateVersion7(), " ", AccrualBases.Invoiced, 1m));
        Assert.Throws<ArgumentException>(() => new StatementLine(Guid.CreateVersion7(), Guid.CreateVersion7(), Guid.CreateVersion7(), EntryRoles.Primary, " ", 1m));
    }

    [Fact]
    public void AnEntryBecomesSettled_OnlyWhenEverythingEffectiveHasBeenPaid()
    {
        var entry = NewEntry(commission: 1000m, eligible: 1000m);

        entry.AddStatementPayment(400m);
        Assert.Equal(400m, entry.SettledAmount);
        Assert.Equal(EntryStatuses.Eligible, entry.Status);

        entry.AddStatementPayment(600m);
        Assert.Equal(1000m, entry.SettledAmount);
        Assert.Equal(EntryStatuses.Settled, entry.Status);
    }

    [Fact]
    public void AnEntryThatIsOnlyPartlyReleased_IsNotSettledByPayingWhatIsReleased()
    {
        var entry = NewEntry(commission: 1000m, eligible: 500m);

        entry.AddStatementPayment(500m);

        Assert.Equal(500m, entry.SettledAmount);
        Assert.Equal(EntryStatuses.Eligible, entry.Status);
    }

    [Fact]
    public void AnEntryWithNothingPaid_IsNeverSettled()
    {
        var entry = NewEntry(commission: 0m, eligible: 0m);

        entry.AddStatementPayment(0m);

        Assert.Equal(EntryStatuses.Eligible, entry.Status);
    }

    [Fact]
    public void TakingAPaymentBack_ReopensASettledEntryOnly()
    {
        var settled = NewEntry(commission: 100m, eligible: 100m);
        settled.AddStatementPayment(100m);
        var waiting = NewEntry(commission: 100m, eligible: 50m);
        waiting.AddStatementPayment(50m);
        waiting.ApplyEligibility(0m, 50m, 0.5m, 0.5m, EntryStatuses.PartiallyEligible);

        settled.RemoveStatementPayment(100m);
        waiting.RemoveStatementPayment(50m);

        Assert.Equal(0m, settled.SettledAmount);
        Assert.Equal(EntryStatuses.Eligible, settled.Status);
        Assert.Equal(0m, waiting.SettledAmount);
        Assert.Equal(EntryStatuses.PartiallyEligible, waiting.Status);
    }

    private static Statement NewStatement() =>
        new(Guid.CreateVersion7(), "EC-2026-00001", PeriodTypes.Custom, new DateOnly(2026, 1, 1), new DateOnly(2026, 3, 31), "CHF");

    private static CommissionEntry NewEntry(decimal commission, decimal eligible)
    {
        var entry = new CommissionEntry(Guid.CreateVersion7(), EntryRoles.Primary, Guid.CreateVersion7(), Guid.CreateVersion7(), AccrualBases.Invoiced, "CHF", new DateOnly(2026, 2, 10));
        entry.SetAmounts(commission * 10m, commission);
        entry.ApplyEligibility(0m, eligible, 1m, 1m, EntryStatuses.Eligible);
        return entry;
    }
}

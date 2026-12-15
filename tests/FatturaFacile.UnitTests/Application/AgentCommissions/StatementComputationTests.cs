// <copyright file="StatementComputationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AgentCommissions.Statements;
using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.AgentCommissions;

public sealed class StatementComputationTests
{
    private static readonly DateOnly Start = new(2026, 1, 1);

    private static readonly DateOnly End = new(2026, 3, 31);

    [Fact]
    public async Task APeriodThatEndsBeforeItStarts_IsRefused()
    {
        var world = new StatementsHarness();
        var agent = world.AddAgent("Anna");

        var refusal = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => world.Computer.ComputeAsync(agent, End, Start, balance: null, CancellationToken.None));

        Assert.Equal(StatementErrors.InvalidPeriod, refusal.Code);
        await Assert.ThrowsAsync<ArgumentNullException>(() => world.Computer.ComputeAsync(null!, Start, End, balance: null, CancellationToken.None));
    }

    [Fact]
    public async Task APeriodThatSpansTwoYears_IsRefused()
    {
        var world = new StatementsHarness();
        var agent = world.AddAgent("Anna");

        var refusal = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => world.Computer.ComputeAsync(agent, new DateOnly(2025, 12, 1), new DateOnly(2026, 1, 31), balance: null, CancellationToken.None));

        Assert.Equal(StatementErrors.PeriodSpansYears, refusal.Code);
    }

    [Fact]
    public async Task APeriodThatOverlapsADrawnStatement_IsRefusedUnlessItWasVoided()
    {
        var world = new StatementsHarness();
        world.AddStatutoryParameters();
        var agent = world.AddAgent("Anna");
        var drawn = new Statement(agent.Id, "EC-2026-00001", PeriodTypes.Custom, Start, End, "CHF");
        world.Statements.Items.Add(drawn);

        var refusal = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => world.Computer.ComputeAsync(agent, End, new DateOnly(2026, 6, 30), balance: null, CancellationToken.None));
        drawn.Void();
        var afterVoid = await world.Computer.ComputeAsync(agent, End, new DateOnly(2026, 6, 30), balance: null, CancellationToken.None);

        Assert.Equal(StatementErrors.PeriodOverlap, refusal.Code);
        Assert.Empty(afterVoid.Lines);
        var other = world.AddAgent("Bruno");
        Assert.Empty((await world.Computer.ComputeAsync(other, Start, End, balance: null, CancellationToken.None)).Lines);
    }

    [Fact]
    public async Task ANothingToSettlePeriod_HasNoLinesAndTheDefaultCurrency()
    {
        var world = new StatementsHarness();
        world.AddStatutoryParameters();
        var agent = world.AddAgent("Anna");

        var computed = await world.Computer.ComputeAsync(agent, Start, End, balance: null, CancellationToken.None);

        Assert.Empty(computed.Lines);
        Assert.Equal("EUR", computed.Summary.Currency);
        Assert.Equal(0, computed.Summary.LinesCount);
        Assert.Equal(0m, computed.Summary.GrossCommission);
    }

    [Fact]
    public async Task TheLinesAreWhatIsReleasedByTheEndOfThePeriodAndNotSettledYet()
    {
        var world = new StatementsHarness();
        world.AddStatutoryParameters();
        var agent = world.AddAgent("Anna");
        _ = world.AddEntry(agent, "B-2", 4000m, 400m, new DateOnly(2026, 3, 5), role: EntryRoles.ParentOverride);
        world.Contacts.Items[^1].SetLegalProfile(null, "Bianchi", null, null);
        _ = world.AddEntry(agent, "A-1", 10000m, 1000m, new DateOnly(2026, 2, 10));
        _ = world.AddEntry(agent, "Z-9", 500m, 50m, new DateOnly(2026, 4, 2));
        var zero = world.AddEntry(agent, "ZERO", 100m, 0m, new DateOnly(2026, 2, 1));
        var done = world.AddEntry(agent, "DONE", 100m, 10m, new DateOnly(2026, 2, 1));
        done.RecordSettled(10m);

        var computed = await world.Computer.ComputeAsync(agent, Start, End, balance: null, CancellationToken.None);

        Assert.Equal(["A-1", "B-2"], computed.Lines.Select(l => l.InvoiceNumber));
        Assert.Equal(["Cantina Rossi", "Bianchi"], computed.Lines.Select(l => l.CustomerName));
        Assert.Equal([10000m, 4000m], computed.Lines.Select(l => l.BaseAmount));
        Assert.Equal(["primary", "parent_override"], computed.Lines.Select(l => l.Role));
        Assert.Equal(10m, computed.Lines[0].Rate);
        Assert.Equal("CHF", computed.Summary.Currency);
        Assert.Equal(2, computed.Summary.LinesCount);
        Assert.Equal(10000m, computed.Summary.BaseTotal);
        Assert.Equal(1000m, computed.Summary.OwnCommissionTotal);
        Assert.Equal(400m, computed.Summary.OverrideCommissionTotal);
        Assert.Equal(1400m, computed.Summary.GrossCommission);
        Assert.Equal(0m, computed.Summary.ClawbackTotal);
        Assert.NotNull(zero);
    }

    [Fact]
    public async Task TheCustomerIsTheCompanyNameElseThePerson_AndAMissingInvoiceLeavesItBlank()
    {
        var world = new StatementsHarness();
        world.AddStatutoryParameters();
        var agent = world.AddAgent("Anna");
        _ = world.AddEntry(agent, "P-1", 100m, 10m, new DateOnly(2026, 1, 10));
        world.Contacts.Items.Single().SetLegalProfile(null, null, "Mario", "Bianchi");
        var orphan = world.AddEntry(agent, "O-1", 100m, 10m, new DateOnly(2026, 1, 20));
        world.Invoices.Items.Remove(world.Invoices.Items.Single(i => i.Id == orphan.InvoiceId));
        var noContact = world.AddEntry(agent, "C-1", 100m, 10m, new DateOnly(2026, 1, 30));
        world.Contacts.Items.RemoveAt(world.Contacts.Items.Count - 1);

        var computed = await world.Computer.ComputeAsync(agent, Start, End, balance: null, CancellationToken.None);

        var byInvoice = computed.Lines.ToDictionary(l => l.EntryId);
        Assert.Equal("Mario Bianchi", computed.Lines.Single(l => string.Equals(l.InvoiceNumber, "P-1", StringComparison.Ordinal)).CustomerName);
        Assert.Null(byInvoice[orphan.Id].InvoiceNumber);
        Assert.Null(byInvoice[orphan.Id].InvoiceDate);
        Assert.Null(byInvoice[orphan.Id].CustomerName);
        Assert.Equal("C-1", byInvoice[noContact.Id].InvoiceNumber);
        Assert.Null(byInvoice[noContact.Id].CustomerName);
    }

    [Fact]
    public async Task AReversalAfterAStatement_BecomesANegativeLineAndAClawback()
    {
        var world = new StatementsHarness();
        world.AddStatutoryParameters();
        var agent = world.AddAgent("Anna");
        var entry = world.AddEntry(agent, "A-1", 10000m, 1000m, new DateOnly(2026, 2, 10));
        var first = await world.GenerateAsync(agent, Start, End);
        entry.ApplyEligibility(300m, 700m, 1m, 1m, EntryStatuses.Eligible);
        world.Movements.Items.Add(new EntryMovement(entry.Id, MovementKinds.CreditNote, -300m, new DateOnly(2026, 4, 5), note: null));

        var computed = await world.Computer.ComputeAsync(agent, new DateOnly(2026, 4, 1), new DateOnly(2026, 6, 30), balance: world.Balances.Items.Single(), CancellationToken.None);

        Assert.Equal(StatementStatuses.Draft, first.Status);
        var line = Assert.Single(computed.Lines);
        Assert.Equal(-300m, line.CommissionAmount);
        Assert.Equal(-3000m, line.BaseAmount);
        Assert.Equal(-300m, computed.Summary.ClawbackTotal);
        Assert.Equal(-300m, computed.Summary.GrossCommission);
        Assert.Equal(-300m, computed.Summary.OwnCommissionTotal);
        Assert.True(computed.Summary.Fiscal.EnasarcoBase < 0m);
    }

    [Fact]
    public async Task TheBlockedAmount_IsTheCollectedCommissionThatWaitsForTheBank()
    {
        var world = new StatementsHarness();
        world.AddStatutoryParameters();
        var agent = world.AddAgent("Anna");
        var waiting = world.AddEntry(agent, "W-1", 5000m, 500m, new DateOnly(2026, 2, 1), basis: AccrualBases.Collected);
        waiting.ApplyEligibility(0m, 0m, 0m, 0m, EntryStatuses.PendingCollection);
        var partial = world.AddEntry(agent, "W-2", 2000m, 300m, new DateOnly(2026, 2, 2), basis: AccrualBases.Collected);
        partial.ApplyEligibility(0m, 200m, 0.5m, 0.5m, EntryStatuses.PartiallyEligible);
        var invoiced = world.AddEntry(agent, "W-3", 1000m, 100m, new DateOnly(2026, 2, 3));
        invoiced.ApplyEligibility(0m, 0m, 0m, 0m, EntryStatuses.PendingCollection);
        var cancelled = world.AddEntry(agent, "W-4", 1000m, 100m, new DateOnly(2026, 2, 4), basis: AccrualBases.Collected);
        cancelled.ApplyEligibility(0m, 0m, 0m, 0m, EntryStatuses.Cancelled);

        var summary = (await world.Computer.ComputeAsync(agent, Start, End, balance: null, CancellationToken.None)).Summary;

        Assert.Equal(600m, summary.BlockedAmount);
    }

    [Fact]
    public async Task ThePreviewOfAnAgentWithoutABalance_StartsFromAnEmptyYear()
    {
        var world = new StatementsHarness();
        world.AddStatutoryParameters();
        var agent = world.AddAgent("Anna");
        _ = world.AddEntry(agent, "A-1", 10000m, 1000m, new DateOnly(2026, 2, 10));
        var handler = new PreviewStatementQueryHandler(world.Reader, world.Computer);

        var preview = await handler.Handle(new PreviewStatementQuery { AgentProfileId = new(agent.Id), PeriodStart = new(Start), PeriodEnd = new(End) }, CancellationToken.None);

        Assert.Equal(agent.Id, preview.AgentProfileId);
        Assert.Equal("1000.00", preview.GrossCommission);
        Assert.Equal("85.00", preview.Fiscal.EnasarcoAgent);
        Assert.Equal(1, preview.LinesCount);
        Assert.Empty(world.Statements.Added);
        Assert.Empty(world.Balances.Added);
        Assert.Equal(0, world.Saves);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
        var missing = await Assert.ThrowsAsync<FieldRuleViolationException>(() => handler.Handle(new PreviewStatementQuery { AgentProfileId = new(Guid.NewGuid()), PeriodStart = new(Start), PeriodEnd = new(End) }, CancellationToken.None));
        Assert.Equal("agent_profile_id", missing.Field);
    }
}

// <copyright file="StatementGenerationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AgentCommissions.Statements;
using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.AgentCommissions;

public sealed class StatementGenerationTests
{
    private static readonly DateOnly Start = new(2026, 1, 1);

    private static readonly DateOnly End = new(2026, 3, 31);

    [Fact]
    public async Task AStatement_IsDrawnWithItsLinesItsFiguresAndTheNewBalanceOfTheYear()
    {
        var world = Seeded(out var agent, out var primary, out var overridden);
        var command = new GenerateStatementCommand { AgentProfileId = new(agent.Id), PeriodStart = new(Start), PeriodEnd = new(End), PeriodType = new(PeriodTypes.Quarterly) };

        var dto = await world.Generator.Handle(command, CancellationToken.None);

        Assert.Equal("EC-2026-00001", dto.Number);
        Assert.Equal(StatementStatuses.Draft, dto.Status);
        Assert.Equal(PeriodTypes.Quarterly, dto.PeriodType);
        Assert.Equal("CHF", dto.Currency);
        Assert.Equal("Anna", dto.AgentName);
        Assert.Equal("anna@agents.test", dto.AgentEmail);
        Assert.Equal(SettlementChannels.Invoice, dto.SettlementChannel);
        Assert.Equal("10000.00", dto.BaseTotal);
        Assert.Equal("1000.00", dto.OwnCommissionTotal);
        Assert.Equal("400.00", dto.OverrideCommissionTotal);
        Assert.Equal("0.00", dto.ClawbackTotal);
        Assert.Equal("1400.00", dto.GrossCommission);
        Assert.Equal("1400.00", dto.EnasarcoBase);
        Assert.Equal("119.00", dto.EnasarcoAgent);
        Assert.Equal("119.00", dto.EnasarcoCompany);
        Assert.Equal("56.00", dto.FirrAccrual);
        Assert.Equal("640.50", dto.WithholdingBase);
        Assert.Equal("147.32", dto.WithholdingAmount);
        Assert.Equal("308.00", dto.VatAmount);
        Assert.Equal("1441.68", dto.NetPayable);
        Assert.Equal("0.00", dto.BlockedAmount);
        Assert.False(dto.MassimaleReached);
        Assert.Equal(0, dto.SentCount);
        Assert.Null(dto.ApprovedAt);
        Assert.Equal(["A-1", "B-2"], dto.Lines!.Select(l => l.InvoiceNumber));
        Assert.Equal(["1000.00", "400.00"], dto.Lines!.Select(l => l.CommissionAmount));
        Assert.Equal("10.0000", dto.Lines![0].Rate);
        Assert.Equal(2, world.Lines.Added.Count);
        Assert.Equal(1, world.Saves);

        var stored = world.Statements.Items.Single();
        Assert.Equal(world.ActorId, stored.FiscalSnapshot!.Value.GetProperty("actor").GetGuid());
        Assert.Equal("0.00", stored.FiscalSnapshot.Value.GetProperty("balance_before").GetProperty("commission_ytd").GetString());
        Assert.Equal("22.0000", stored.FiscalSnapshot.Value.GetProperty("fiscal").GetProperty("vat_rate").GetString());
        Assert.Equal(1000m, primary.SettledAmount);
        Assert.Equal(EntryStatuses.Settled, primary.Status);
        Assert.Equal(400m, overridden.SettledAmount);
        var balance = Assert.Single(world.Balances.Added);
        Assert.Equal(1400m, balance.CommissionYtd);
        Assert.Equal(1400m, balance.EnasarcoBaseYtd);
        Assert.Equal(119m, balance.EnasarcoAgentYtd);
        Assert.Equal(56m, balance.FirrYtd);
        Assert.Equal(40000m, balance.Massimale);
        Assert.Equal(500m, balance.Minimale);
    }

    [Fact]
    public async Task TheNextStatementOfTheYear_FollowsTheNumberAndUpdatesTheExistingBalance()
    {
        var world = Seeded(out var agent, out _, out _);
        _ = await world.GenerateAsync(agent, Start, End);
        _ = world.AddEntry(agent, "A-3", 2000m, 200m, new DateOnly(2026, 5, 5));

        var second = await world.GenerateAsync(agent, new DateOnly(2026, 4, 1), new DateOnly(2026, 6, 30));

        Assert.Equal("EC-2026-00002", second.Number);
        Assert.Equal(PeriodTypes.Custom, second.PeriodType);
        Assert.Single(world.Balances.Items);
        Assert.Single(world.Balances.Added);
        Assert.Contains(world.Balances.Items.Single(), world.Balances.Updated);
        Assert.Equal(1600m, world.Balances.Items.Single().CommissionYtd);
    }

    [Fact]
    public async Task APeriodWithNothingDue_IsRefusedAndSavesNothing()
    {
        var world = new StatementsHarness();
        world.AddStatutoryParameters();
        var agent = world.AddAgent("Anna");

        var refusal = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => world.GenerateAsync(agent, Start, End));

        Assert.Equal(StatementErrors.NothingToSettle, refusal.Code);
        Assert.Equal(0, world.Saves);
        Assert.Empty(world.Statements.Items);
        await Assert.ThrowsAsync<ArgumentNullException>(() => world.Generator.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task AnUnknownAgent_IsRefusedAsAWrongField()
    {
        var world = new StatementsHarness();
        var command = new GenerateStatementCommand { AgentProfileId = new(Guid.NewGuid()), PeriodStart = new(Start), PeriodEnd = new(End) };

        var refusal = await Assert.ThrowsAsync<FieldRuleViolationException>(() => world.Generator.Handle(command, CancellationToken.None));

        Assert.Equal("agent_profile_id", refusal.Field);
        Assert.Equal(StatementErrors.AgentInvalid, refusal.Code);
    }

    [Fact]
    public async Task TheListFilters_AgentStatusAndYear_AndPages()
    {
        var world = Seeded(out var agent, out _, out _);
        var other = world.AddAgent("Bruno");
        _ = world.AddEntry(other, "X-1", 1000m, 100m, new DateOnly(2025, 12, 10));
        _ = await world.GenerateAsync(agent, Start, End);
        _ = world.AddEntry(agent, "A-3", 2000m, 200m, new DateOnly(2026, 5, 5));
        _ = await world.GenerateAsync(agent, new DateOnly(2026, 4, 1), new DateOnly(2026, 6, 30));
        _ = await world.GenerateAsync(other, new DateOnly(2025, 12, 1), new DateOnly(2025, 12, 31));
        world.Statements.Items[0].Approve(world.ActorId, world.Clock.Object.UtcNow);
        var handler = new ListStatementsQueryHandler(world.Statements, world.Reader, new FakeQueryExecutor());

        var all = await handler.Handle(new ListStatementsQuery(null, null, null, null, null), CancellationToken.None);
        var ofAgent = await handler.Handle(new ListStatementsQuery(agent.Id.ToString(), null, null, null, null), CancellationToken.None);
        var approved = await handler.Handle(new ListStatementsQuery(null, "approved", null, null, null), CancellationToken.None);
        var of2025 = await handler.Handle(new ListStatementsQuery(null, null, "2025", null, null), CancellationToken.None);
        var firstPage = await handler.Handle(new ListStatementsQuery(null, null, null, "1", "1"), CancellationToken.None);
        var lastPage = await handler.Handle(new ListStatementsQuery(null, null, null, "2", "2"), CancellationToken.None);
        var beyond = await handler.Handle(new ListStatementsQuery(null, null, null, "1", "9"), CancellationToken.None);
        var badPage = await handler.Handle(new ListStatementsQuery(null, null, null, null, "0"), CancellationToken.None);

        Assert.Equal(["EC-2026-00002", "EC-2026-00001", "EC-2025-00001"], all.Items.Select(s => s.Number));
        Assert.All(all.Items, s => Assert.Null(s.Lines));
        Assert.Equal(["Anna", "Anna", "Bruno"], all.Items.Select(s => s.AgentName));
        Assert.Equal(3, all.Total);
        Assert.Equal(25, all.PerPage);
        Assert.Equal(1, all.LastPage);
        Assert.Equal(2, ofAgent.Total);
        Assert.Equal(["EC-2026-00001"], approved.Items.Select(s => s.Number));
        Assert.Equal(["EC-2025-00001"], of2025.Items.Select(s => s.Number));
        Assert.Equal(["EC-2026-00002"], firstPage.Items.Select(s => s.Number));
        Assert.Equal(3, firstPage.LastPage);
        Assert.Equal(["EC-2025-00001"], lastPage.Items.Select(s => s.Number));
        Assert.Empty(beyond.Items);
        Assert.Equal(1, badPage.CurrentPage);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task AStatement_IsShownWithItsLinesAndAMissingOneIsNotFound()
    {
        var world = Seeded(out var agent, out _, out _);
        var statement = await world.GenerateAsync(agent, Start, End);
        var handler = new GetStatementQueryHandler(world.Reader);

        var shown = await handler.Handle(new GetStatementQuery(statement.Id), CancellationToken.None);
        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetStatementQuery(Guid.NewGuid()), CancellationToken.None));

        Assert.Equal(statement.Number, shown.Number);
        Assert.Equal(2, shown.Lines!.Count);
        Assert.Equal(StatementErrors.NotFound, missing.Code);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task AStatementWhoseAgentWasRemoved_IsStillListedWithoutAName()
    {
        var world = Seeded(out var agent, out _, out _);
        var statement = await world.GenerateAsync(agent, Start, End);
        world.Profiles.Items.Clear();

        var shown = await world.Reader.ShowAsync(statement.Id, CancellationToken.None);
        var listed = await world.Reader.ListAsync([statement], CancellationToken.None);
        var empty = await world.Reader.ListAsync([], CancellationToken.None);

        Assert.Null(shown.AgentName);
        Assert.Null(shown.SettlementChannel);
        Assert.Null(listed.Single().AgentName);
        Assert.Empty(empty);
        await Assert.ThrowsAsync<ArgumentNullException>(() => world.Reader.ShowAsync(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => world.Reader.ListAsync(null!, CancellationToken.None));
    }

    private static StatementsHarness Seeded(out AgentProfile agent, out CommissionEntry primary, out CommissionEntry overridden)
    {
        var world = new StatementsHarness();
        world.AddStatutoryParameters();
        agent = world.AddAgent("Anna");
        primary = world.AddEntry(agent, "A-1", 10000m, 1000m, new DateOnly(2026, 2, 10));
        overridden = world.AddEntry(agent, "B-2", 4000m, 400m, new DateOnly(2026, 3, 5), role: EntryRoles.ParentOverride);
        return world;
    }
}

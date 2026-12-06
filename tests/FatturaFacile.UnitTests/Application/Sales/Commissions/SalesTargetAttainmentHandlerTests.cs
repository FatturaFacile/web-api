// <copyright file="SalesTargetAttainmentHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Commissions;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Commissions;

public sealed class SalesTargetAttainmentHandlerTests
{
    private static readonly DateOnly Day = new(2026, 2, 10);

    private readonly CommissionsHarness _kit = new();

    [Fact]
    public async Task Attainment_ComparesAnAgentTargetWithTheNetSalesOfTheAgent()
    {
        var rita = _kit.AddRepresentative(name: "Rita");
        var bruno = _kit.AddRepresentative(name: "Bruno");
        var target = _kit.AddTarget(rita.Id, null, new DateOnly(2026, 1, 1), new DateOnly(2026, 3, 31), 1000m);
        _ = _kit.AddInvoice(Day, 600m, rita.Id, number: "INV-1");
        _ = _kit.AddInvoice(Day, 250m, order: _kit.AddOrder(rita.Id).Id, number: "INV-2");
        _ = _kit.AddInvoice(Day, 100m, rita.Id, type: InvoiceTypes.CreditNote, number: "CN-1");
        _ = _kit.AddInvoice(Day, 5000m, bruno.Id, number: "INV-3");
        _ = _kit.AddInvoice(Day, 700m, rita.Id, currency: "USD", number: "INV-4");
        _ = _kit.AddInvoice(Day.AddMonths(-3), 900m, rita.Id, number: "INV-5");

        var rows = await Handler().Handle(Query(), CancellationToken.None);

        var row = Assert.Single(rows);
        Assert.Equal((target.Id, "agent", rita.Id, "Rita", "EUR"), (row.TargetId, row.OwnerType, row.OwnerId, row.OwnerName, row.Currency));
        Assert.Equal((1000m, 750m, 75m), (row.TargetAmount, row.ActualAmount, row.AttainmentPercent));
        Assert.Equal((new DateOnly(2026, 1, 1), new DateOnly(2026, 3, 31)), (row.PeriodStart, row.PeriodEnd));
    }

    [Fact]
    public async Task Attainment_SumsTheAgentsOfATeamTarget()
    {
        var team = _kit.AddTeam("North");
        var rita = _kit.AddRepresentative(team: team.Id);
        var bruno = _kit.AddRepresentative(team: team.Id);
        var outsider = _kit.AddRepresentative();
        _ = _kit.AddTarget(null, team.Id, new DateOnly(2026, 2, 1), new DateOnly(2026, 2, 28), 300m);
        _ = _kit.AddInvoice(Day, 100m, rita.Id, number: "INV-1");
        _ = _kit.AddInvoice(Day, 200m, bruno.Id, number: "INV-2");
        _ = _kit.AddInvoice(Day, 999m, outsider.Id, number: "INV-3");

        var row = Assert.Single(await Handler().Handle(Query(), CancellationToken.None));

        Assert.Equal(("team", team.Id, "North", 300m, 100m), (row.OwnerType, row.OwnerId, row.OwnerName, row.ActualAmount, row.AttainmentPercent));
    }

    [Fact]
    public async Task Attainment_ListsOnlyTheTargetsTouchingThePeriod_InOrderOfStart()
    {
        var rita = _kit.AddRepresentative();
        var later = _kit.AddTarget(rita.Id, null, new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31));
        var earlier = _kit.AddTarget(rita.Id, null, new DateOnly(2026, 1, 1), new DateOnly(2026, 3, 1));
        _ = _kit.AddTarget(rita.Id, null, new DateOnly(2025, 1, 1), new DateOnly(2025, 12, 31));
        _ = _kit.AddTarget(rita.Id, null, new DateOnly(2026, 4, 1), new DateOnly(2026, 4, 30));

        var rows = await Handler().Handle(new GetSalesTargetAttainmentQuery("2026-03-01", "2026-03-31"), CancellationToken.None);

        Assert.Equal([earlier.Id, later.Id], rows.Select(r => r.TargetId));
    }

    [Fact]
    public async Task Attainment_OfATargetWithoutPositiveGoal_HasNoPercentage()
    {
        var rita = _kit.AddRepresentative();
        var target = _kit.AddTarget(rita.Id, null, new DateOnly(2026, 1, 1), new DateOnly(2026, 3, 31));
        typeof(SalesTarget).GetField("<TargetAmount>k__BackingField", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.SetValue(target, 0m);

        var row = Assert.Single(await Handler().Handle(Query(), CancellationToken.None));

        Assert.Null(row.AttainmentPercent);
    }

    [Fact]
    public async Task Attainment_OfATeamThatWasDeleted_ReadsAsAnAgentTargetWithoutOwner()
    {
        var target = _kit.AddTarget(null, Guid.NewGuid(), new DateOnly(2026, 1, 1), new DateOnly(2026, 3, 31));

        var row = Assert.Single(await Handler().Handle(Query(), CancellationToken.None));

        Assert.Equal((target.Id, "agent", null, null, 0m), (row.TargetId, row.OwnerType, row.OwnerId, row.OwnerName, row.ActualAmount));
    }

    [Fact]
    public async Task Attainment_ShowsAnAgentTheOwnAndTheTeamTargetsOnly()
    {
        var kit = new CommissionsHarness("member");
        var team = kit.AddTeam();
        var own = kit.AddRepresentative(user: kit.UserId, team: team.Id);
        var other = kit.AddRepresentative();
        var mine = kit.AddTarget(own.Id, null, new DateOnly(2026, 1, 1), new DateOnly(2026, 3, 31));
        var shared = kit.AddTarget(null, team.Id, new DateOnly(2026, 1, 1), new DateOnly(2026, 3, 31));
        _ = kit.AddTarget(other.Id, null, new DateOnly(2026, 1, 1), new DateOnly(2026, 3, 31));
        _ = kit.AddTarget(null, kit.AddTeam("Other").Id, new DateOnly(2026, 1, 1), new DateOnly(2026, 3, 31));

        var rows = await Handler(kit).Handle(Query(), CancellationToken.None);

        Assert.Equal(2, rows.Count);
        Assert.Contains(rows, r => r.TargetId == mine.Id);
        Assert.Contains(rows, r => r.TargetId == shared.Id);
    }

    [Fact]
    public async Task Attainment_ShowsNothingToAMemberWithoutARepresentative()
    {
        var kit = new CommissionsHarness("member");
        _ = kit.AddTarget(kit.AddRepresentative().Id, null, new DateOnly(2026, 1, 1), new DateOnly(2026, 3, 31));

        var rows = await Handler(kit).Handle(Query(), CancellationToken.None);

        Assert.Empty(rows);
    }

    [Fact]
    public async Task Attainment_NullRequest_Throws() =>
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private static GetSalesTargetAttainmentQuery Query() => new("2026-01-01", "2026-03-31");

    private GetSalesTargetAttainmentQueryHandler Handler(CommissionsHarness? kit = null)
    {
        kit ??= _kit;
        return new(kit.Guard, kit.Targets, kit.Teams, kit.Representatives, kit.InvoiceReader);
    }
}

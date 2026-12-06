// <copyright file="CommissionSetupHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Commissions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Commissions;

public sealed class CommissionSetupHandlersTests
{
    private readonly CommissionsHarness _kit = new();

    [Fact]
    public async Task Settings_AreCreatedOnTheFirstSave_AndRewrittenAfterwards()
    {
        var expense = Guid.NewGuid();
        var payable = Guid.NewGuid();
        var next = Guid.NewGuid();

        var created = await SettingsHandler().Handle(Settings(expense, payable), CancellationToken.None);
        var updated = await SettingsHandler().Handle(Settings(next, payable), CancellationToken.None);

        var stored = Assert.Single(_kit.Settings.Items);
        Assert.Equal(_kit.TenantId, stored.TenantId);
        Assert.Equal((expense, payable), (created.ExpenseAccountId, created.PayableAccountId));
        Assert.Equal((next, payable, created.Id), (updated.ExpenseAccountId, updated.PayableAccountId, updated.Id));
        Assert.Single(_kit.Settings.Added);
    }

    [Fact]
    public async Task Settings_NeedACommissionManager()
    {
        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => SettingsHandler(new CommissionsHarness("member")).Handle(Settings(Guid.NewGuid(), Guid.NewGuid()), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => SettingsHandler().Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Team_IsCreatedWithTheListedRepresentatives()
    {
        var rita = _kit.AddRepresentative();
        var bruno = _kit.AddRepresentative();
        var outsider = _kit.AddRepresentative();
        var command = new CreateSalesTeamCommand
        {
            Name = new Optional<string?>("North"),
            SalesRepresentativeIds = new Optional<IReadOnlyList<string>?>([rita.Id.ToString(), bruno.Id.ToString(), rita.Id.ToString()]),
        };

        var dto = await TeamHandler().Handle(command, CancellationToken.None);

        var team = Assert.Single(_kit.Teams.Added);
        Assert.Equal(("North", _kit.TenantId, team.Id), (dto.Name, team.TenantId, dto.Id));
        Assert.Equal((team.Id, team.Id, null), (rita.SalesTeamId, bruno.SalesTeamId, outsider.SalesTeamId));
    }

    [Fact]
    public async Task Team_WithoutRepresentatives_IsCreatedEmpty()
    {
        var command = new CreateSalesTeamCommand { Name = new Optional<string?>("Solo") };

        var dto = await TeamHandler().Handle(command, CancellationToken.None);

        Assert.Equal("Solo", dto.Name);
    }

    [Fact]
    public async Task Team_NeedsACommissionManager()
    {
        var command = new CreateSalesTeamCommand { Name = new Optional<string?>("North") };

        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => TeamHandler(new CommissionsHarness("member")).Handle(command, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => TeamHandler().Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Target_IsStoredForARepresentativeOrATeam()
    {
        var rita = _kit.AddRepresentative();
        var team = _kit.AddTeam();

        var agent = await TargetHandler().Handle(Target(rita.Id, null), CancellationToken.None);
        var group = await TargetHandler().Handle(Target(null, team.Id) with { TargetAmount = new Optional<decimal?>(1234.567m), Currency = new Optional<string?>("chf") }, CancellationToken.None);

        Assert.Equal(2, _kit.Targets.Added.Count);
        Assert.All(_kit.Targets.Added, t => Assert.Equal(_kit.TenantId, t.TenantId));
        Assert.Equal((rita.Id, null, 1000m, "EUR"), (agent.SalesRepresentativeId, agent.SalesTeamId, agent.TargetAmount, agent.Currency));
        Assert.Equal((null, team.Id, 1234.57m, "CHF"), (group.SalesRepresentativeId, group.SalesTeamId, group.TargetAmount, group.Currency));
    }

    [Fact]
    public async Task Target_NeedsACommissionManager()
    {
        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => TargetHandler(new CommissionsHarness("member")).Handle(Target(Guid.NewGuid(), null), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => TargetHandler().Handle(null!, CancellationToken.None));
    }

    private static SaveCommissionSettingsCommand Settings(Guid expense, Guid payable) => new()
    {
        ExpenseAccountId = new Optional<Guid?>(expense),
        PayableAccountId = new Optional<Guid?>(payable),
    };

    private static SaveSalesTargetCommand Target(Guid? representative, Guid? team) => new()
    {
        SalesRepresentativeId = new Optional<Guid?>(representative),
        SalesTeamId = new Optional<Guid?>(team),
        PeriodStart = new Optional<DateOnly?>(new DateOnly(2026, 1, 1)),
        PeriodEnd = new Optional<DateOnly?>(new DateOnly(2026, 3, 31)),
        TargetAmount = new Optional<decimal?>(1000m),
        Currency = new Optional<string?>("EUR"),
    };

    private SaveCommissionSettingsCommandHandler SettingsHandler(CommissionsHarness? kit = null)
    {
        kit ??= _kit;
        return new(kit.Guard, kit.Settings, kit.Tenants.Object, kit.UnitOfWork.Object, TestMapper.Create());
    }

    private CreateSalesTeamCommandHandler TeamHandler(CommissionsHarness? kit = null)
    {
        kit ??= _kit;
        return new(kit.Guard, kit.Teams, kit.Representatives, kit.Tenants.Object, kit.UnitOfWork.Object, TestMapper.Create());
    }

    private SaveSalesTargetCommandHandler TargetHandler(CommissionsHarness? kit = null)
    {
        kit ??= _kit;
        return new(kit.Guard, kit.Targets, kit.Tenants.Object, kit.UnitOfWork.Object, TestMapper.Create());
    }
}

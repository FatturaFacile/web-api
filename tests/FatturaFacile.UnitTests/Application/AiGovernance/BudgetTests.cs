// <copyright file="BudgetTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiGovernance.Budgets;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.AiGovernance;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.AiGovernance;

public sealed class BudgetTests
{
    private readonly AiGovernanceHarness _h = new();

    [Fact]
    public async Task CreateValidator_AcceptsABudgetWithACurrencyAndALimit()
    {
        var validator = new CreateBudgetCommandValidator();
        var command = new CreateBudgetCommand
        {
            Currency = new Optional<string?>("CHF"),
            FeatureCode = new Optional<string?>(FeatureCodes.Ocr),
            MonthlyTokenLimit = new Optional<decimal?>(1_000_000m),
            MonthlyCostLimit = new Optional<decimal?>(50.5m),
            AlertThresholdPercent = new Optional<int?>(75),
            HardCapEnabled = new Optional<bool?>(false),
        };

        Assert.True((await validator.ValidateAsync(command)).IsValid);
        Assert.True((await validator.ValidateAsync(new CreateBudgetCommand { Currency = new Optional<string?>("EUR"), MonthlyCostLimit = new Optional<decimal?>(1m) })).IsValid);
    }

    [Fact]
    public async Task CreateValidator_ReportsEveryProblem()
    {
        var validator = new CreateBudgetCommandValidator();

        var empty = await validator.ValidateAsync(new CreateBudgetCommand());
        var wrong = await validator.ValidateAsync(new CreateBudgetCommand
        {
            Currency = new Optional<string?>("USD"),
            FeatureCode = new Optional<string?>("nope"),
            MonthlyTokenLimit = new Optional<decimal?>(1.5m),
            MonthlyCostLimit = new Optional<decimal?>(-1m),
            AlertThresholdPercent = new Optional<int?>(0),
            HardCapEnabled = new Optional<bool?>(value: null),
        });
        var bounds = await validator.ValidateAsync(new CreateBudgetCommand
        {
            Currency = new Optional<string?>("CHF"),
            MonthlyTokenLimit = new Optional<decimal?>(AiTokenBudget.MaxTokenLimit + 1),
            MonthlyCostLimit = new Optional<decimal?>(AiTokenBudget.MaxCostLimit + 1),
            AlertThresholdPercent = new Optional<int?>(101),
            FeatureCode = new Optional<string?>(value: null),
        });

        string[] emptyFields = ["currency", "monthly_token_limit"];
        string[] emptyFieldsActual = [.. empty.Errors.Select(e => e.PropertyName)];
        Assert.Equal(emptyFields, emptyFieldsActual);
        Assert.Contains("currency", wrong.Errors.Select(e => e.PropertyName));
        Assert.Contains("feature_code", wrong.Errors.Select(e => e.PropertyName));
        Assert.Contains("monthly_token_limit", wrong.Errors.Select(e => e.PropertyName));
        Assert.Contains("monthly_cost_limit", wrong.Errors.Select(e => e.PropertyName));
        Assert.Contains("alert_threshold_percent", wrong.Errors.Select(e => e.PropertyName));
        Assert.Contains("hard_cap_enabled", wrong.Errors.Select(e => e.PropertyName));
        string[] boundFields = ["feature_code", "monthly_token_limit", "monthly_cost_limit", "alert_threshold_percent"];
        string[] boundFieldsActual = [.. bounds.Errors.Select(e => e.PropertyName)];
        Assert.Equal(boundFields, boundFieldsActual);
    }

    [Fact]
    public async Task UpdateValidator_AllowsAPartialChangeButNotAnInvalidOne()
    {
        var validator = new UpdateBudgetCommandValidator();

        Assert.True((await validator.ValidateAsync(new UpdateBudgetCommand())).IsValid);
        Assert.True((await validator.ValidateAsync(new UpdateBudgetCommand { MonthlyTokenLimit = new Optional<decimal?>(value: null), UserId = new Optional<Guid?>(value: null) })).IsValid);
        Assert.False((await validator.ValidateAsync(new UpdateBudgetCommand { Currency = new Optional<string?>(value: null) })).IsValid);
        Assert.False((await validator.ValidateAsync(new UpdateBudgetCommand { AlertThresholdPercent = new Optional<int?>(101) })).IsValid);
    }

    [Fact]
    public void ApplyTo_ChangesOnlyTheFieldsThatWereSent()
    {
        var budget = new AiTokenBudget { MonthlyTokenLimit = 10, MonthlyCostLimit = 5m, UserId = Guid.CreateVersion7(), DepartmentId = Guid.CreateVersion7(), Currency = "CHF" };
        var untouched = budget.AlertThresholdPercent;

        new UpdateBudgetCommand
        {
            UserId = new Optional<Guid?>(value: null),
            Currency = new Optional<string?>("EUR"),
            FeatureCode = new Optional<string?>(FeatureCodes.Rag),
            MonthlyTokenLimit = new Optional<decimal?>(value: null),
            MonthlyCostLimit = new Optional<decimal?>(12.34567m),
            HardCapEnabled = new Optional<bool?>(false),
        }.ApplyTo(budget);

        Assert.Null(budget.UserId);
        Assert.NotNull(budget.DepartmentId);
        Assert.Equal("EUR", budget.Currency);
        Assert.Equal(FeatureCodes.Rag, budget.FeatureCode);
        Assert.Null(budget.MonthlyTokenLimit);
        Assert.Equal(12.3457m, budget.MonthlyCostLimit);
        Assert.False(budget.HardCapEnabled);
        Assert.Equal(untouched, budget.AlertThresholdPercent);

        var department = Guid.CreateVersion7();
        new UpdateBudgetCommand { DepartmentId = new Optional<Guid?>(department), MonthlyTokenLimit = new Optional<decimal?>(99m), MonthlyCostLimit = new Optional<decimal?>(value: null), AlertThresholdPercent = new Optional<int?>(90) }.ApplyTo(budget);
        Assert.Equal(department, budget.DepartmentId);
        Assert.Equal(99, budget.MonthlyTokenLimit);
        Assert.Null(budget.MonthlyCostLimit);
        Assert.Equal(90, budget.AlertThresholdPercent);
        Assert.Throws<ArgumentNullException>(() => new UpdateBudgetCommand().ApplyTo(null!));
    }

    [Fact]
    public async Task Create_StoresTheBudgetOfAMemberWithItsUsage()
    {
        var member = Guid.CreateVersion7();
        _h.Memberships.Items.Add(new TenantMembership(_h.TenantId, member));
        _ = _h.AddLedger(e => e with { UserId = member, InputTokens = 300, OutputTokens = 200 });
        var handler = new CreateBudgetCommandHandler(_h.Catalogue, _h.Budgets, _h.UnitOfWork.Object, _h.Clock.Object, _h.Calculator);

        var dto = await handler.Handle(new CreateBudgetCommand { UserId = new Optional<Guid?>(member), Currency = new Optional<string?>("CHF"), MonthlyTokenLimit = new Optional<decimal?>(1000m) }, default);

        var stored = Assert.Single(_h.Budgets.Added);
        Assert.Equal(1, _h.Saves);
        Assert.Equal(stored.Id, dto.Id);
        Assert.Equal("user", dto.Level);
        Assert.Equal(1000, dto.MonthlyTokenLimit);
        Assert.Equal(500, dto.Usage.Tokens);
        Assert.Equal(50m, dto.Usage.TokenPercent);
        Assert.Equal("ok", dto.Usage.State);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task Create_RefusesAUserWhoIsNotAMemberOfTheCompany()
    {
        _h.Memberships.Items.Add(new TenantMembership(Guid.CreateVersion7(), Guid.CreateVersion7()));
        var stranger = Guid.CreateVersion7();
        _h.Memberships.Items.Add(new TenantMembership(Guid.CreateVersion7(), stranger));
        var handler = new CreateBudgetCommandHandler(_h.Catalogue, _h.Budgets, _h.UnitOfWork.Object, _h.Clock.Object, _h.Calculator);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => handler.Handle(new CreateBudgetCommand { UserId = new Optional<Guid?>(stranger), Currency = new Optional<string?>("CHF"), MonthlyCostLimit = new Optional<decimal?>(5m) }, default));

        Assert.Contains("user_id", error.Errors.Keys);
        Assert.Empty(_h.Budgets.Added);
    }

    [Fact]
    public async Task Update_ChangesABudgetOrFailsWith404()
    {
        var budget = _h.AddBudget(b => b.MonthlyTokenLimit = 100);
        var handler = new UpdateBudgetCommandHandler(_h.Catalogue, _h.UnitOfWork.Object, _h.Clock.Object, _h.Calculator);

        var dto = await handler.Handle(new UpdateBudgetCommand { Id = budget.Id, MonthlyTokenLimit = new Optional<decimal?>(2000m), FeatureCode = new Optional<string?>(FeatureCodes.Copilot) }, default);

        Assert.Equal(2000, budget.MonthlyTokenLimit);
        Assert.Equal("feature", dto.Level);
        Assert.Equal(1, _h.Saves);
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new UpdateBudgetCommand { Id = Guid.NewGuid() }, default));
        await Assert.ThrowsAsync<RequestValidationException>(() => handler.Handle(new UpdateBudgetCommand { Id = budget.Id, UserId = new Optional<Guid?>(Guid.NewGuid()) }, default));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task Delete_RemovesABudgetOrFailsWith404()
    {
        var budget = _h.AddBudget();
        var handler = new DeleteBudgetCommandHandler(_h.Catalogue, _h.Budgets, _h.UnitOfWork.Object);

        Assert.True(await handler.Handle(new DeleteBudgetCommand(budget.Id), default));

        Assert.Empty(_h.Budgets.Items);
        Assert.Equal(1, _h.Saves);
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new DeleteBudgetCommand(budget.Id), default));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task List_PresentsTheBudgetsWithTheUsageOfTheRequestedPeriod()
    {
        var older = _h.AddBudget(b => b.MonthlyTokenLimit = 1000);
        var newer = _h.AddBudget(b => b.MonthlyTokenLimit = 2000);
        _ = _h.AddLedger(e => e with { At = new DateTime(2026, 5, 3, 0, 0, 0, DateTimeKind.Utc), InputTokens = 100, OutputTokens = 0 });
        _ = _h.AddLedger();
        var handler = new ListBudgetsQueryHandler(_h.Catalogue, _h.Calculator, _h.Clock.Object);

        var june = await handler.Handle(new ListBudgetsQuery(null), default);
        var may = await handler.Handle(new ListBudgetsQuery("2026-05"), default);
        var junk = await handler.Handle(new ListBudgetsQuery("junk"), default);

        Guid[] juneIds = [older.Id, newer.Id];
        Assert.Equal(juneIds.Order(), june.Select(b => b.Id).Order());
        Assert.Equal(1000, june.Single(b => b.Id == older.Id).Usage.Tokens);
        Assert.Equal(100, may.Single(b => b.Id == older.Id).Usage.Tokens);
        Assert.Equal(june.Select(b => b.Usage), junk.Select(b => b.Usage));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public void Usage_ReportsTheStateAgainstTheThresholdAndTheLimits()
    {
        var rows = new[] { Row(tokens: 800, cost: 8m) };

        var warning = BudgetUsageCalculator.Usage(new AiTokenBudget { MonthlyTokenLimit = 1000, AlertThresholdPercent = 80 }, rows);
        var exceeded = BudgetUsageCalculator.Usage(new AiTokenBudget { MonthlyTokenLimit = 800 }, rows);
        var ok = BudgetUsageCalculator.Usage(new AiTokenBudget { MonthlyTokenLimit = 10_000 }, rows);
        var costBound = BudgetUsageCalculator.Usage(new AiTokenBudget { MonthlyCostLimit = 4m, Currency = "CHF" }, rows);
        var noLimit = BudgetUsageCalculator.Usage(new AiTokenBudget(), rows);
        var zeroTokens = BudgetUsageCalculator.Usage(new AiTokenBudget { MonthlyTokenLimit = 0 }, rows);
        var zeroCost = BudgetUsageCalculator.Usage(new AiTokenBudget { MonthlyCostLimit = 0m }, rows);

        Assert.Equal("warning", warning.State);
        Assert.Equal(80m, warning.Percent);
        Assert.Equal("exceeded", exceeded.State);
        Assert.Equal("ok", ok.State);
        Assert.Equal(200m, costBound.CostPercent);
        Assert.Null(costBound.TokenPercent);
        Assert.Equal("exceeded", costBound.State);
        Assert.Equal(0m, noLimit.Percent);
        Assert.Equal("ok", noLimit.State);
        Assert.Null(noLimit.TokenPercent);
        Assert.Equal(100m, zeroTokens.TokenPercent);
        Assert.Equal(100m, zeroCost.CostPercent);
        Assert.Throws<ArgumentNullException>(() => BudgetUsageCalculator.Usage(null!, rows));
        Assert.Throws<ArgumentNullException>(() => BudgetUsageCalculator.Usage(new AiTokenBudget(), null!));
    }

    [Fact]
    public void Usage_CountsOnlyTheRowsTheScopeCoversAndConvertsTheCost()
    {
        var user = Guid.CreateVersion7();
        var department = Guid.CreateVersion7();
        var rows = new[]
        {
            Row(tokens: 100, cost: 10m, user: user, department: department, feature: FeatureCodes.Ocr, currency: "EUR"),
            Row(tokens: 200, cost: 20m, user: Guid.CreateVersion7(), department: department, feature: FeatureCodes.Ocr),
            Row(tokens: 400, cost: 40m, feature: FeatureCodes.Rag),
        };

        var tenant = BudgetUsageCalculator.Usage(new AiTokenBudget { Currency = "CHF", MonthlyTokenLimit = 10_000 }, rows);
        var byUser = BudgetUsageCalculator.Usage(new AiTokenBudget { UserId = user, Currency = "CHF" }, rows);
        var byDepartment = BudgetUsageCalculator.Usage(new AiTokenBudget { DepartmentId = department, Currency = "CHF" }, rows);
        var byFeature = BudgetUsageCalculator.Usage(new AiTokenBudget { FeatureCode = FeatureCodes.Rag, Currency = "CHF" }, rows);

        Assert.Equal(700, tenant.Tokens);
        Assert.Equal(69.4m, tenant.Cost);
        Assert.Equal(100, byUser.Tokens);
        Assert.Equal(9.4m, byUser.Cost);
        Assert.Equal(300, byDepartment.Tokens);
        Assert.Equal(400, byFeature.Tokens);
    }

    [Fact]
    public async Task Catalogue_ListsTheBudgetsOldestFirstAndChecksMembers()
    {
        var first = _h.AddBudget();
        var second = _h.AddBudget();
        var member = Guid.CreateVersion7();
        _h.Memberships.Items.Add(new TenantMembership(_h.TenantId, member));

        var all = await _h.Catalogue.AllAsync(default);

        Assert.Equal(2, all.Count);
        Guid[] bothIds = [first.Id, second.Id];
        Assert.Equal(bothIds.Order(), all.Select(b => b.Id));
        await _h.Catalogue.RequireMemberAsync(null, default);
        await _h.Catalogue.RequireMemberAsync(member, default);
        await Assert.ThrowsAsync<RequestValidationException>(() => _h.Catalogue.RequireMemberAsync(Guid.NewGuid(), default));
    }

    [Fact]
    public async Task Calculator_ReadsOnlyTheLedgerOfThePeriodAndPresentsTheBudgets()
    {
        _ = _h.AddLedger();
        _ = _h.AddLedger(e => e with { At = new DateTime(2026, 1, 2, 0, 0, 0, DateTimeKind.Utc) });
        var budget = _h.AddBudget();

        var rows = await _h.Calculator.LoadAsync("2026-06", default);
        var presented = await _h.Calculator.PresentAsync([budget], "2026-06", default);

        Assert.Single(rows);
        Assert.Equal(1000, presented[0].Usage.Tokens);
        Assert.Equal(budget.Id, presented[0].Id);
        await Assert.ThrowsAsync<ArgumentNullException>(() => _h.Calculator.LoadAsync(null!, default));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _h.Calculator.PresentAsync(null!, "2026-06", default));
        Assert.Throws<ArgumentNullException>(() => BudgetDto.From(null!, presented[0].Usage));
        Assert.Throws<ArgumentNullException>(() => BudgetDto.From(budget, null!));
    }

    private static LedgerUsageRow Row(long tokens, decimal cost, Guid? user = null, Guid? department = null, string feature = "copilot", string currency = "CHF") =>
        new(user, department, feature, "llama3", currency, tokens / 2, tokens - (tokens / 2), tokens, cost);
}

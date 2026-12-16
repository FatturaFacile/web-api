// <copyright file="CreditDunningTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using AutoMapper;
using FatturaFacile.Application.CreditManagement;
using FatturaFacile.Application.CreditManagement.Dunning;
using FatturaFacile.Application.Mapping;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FluentValidation.Results;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.CreditManagement;

/// <summary>The dunning strategies: their entities, form rules, step numbering and the guard on strategies in use.</summary>
public sealed class CreditDunningTests
{
    [Fact]
    public void Entities_StartWithTheirDefaults()
    {
        var tenant = Guid.NewGuid();
        var strategy = new CreditDunningStrategy();
        var step = new CreditDunningStep();
        strategy.AssignTenant(tenant);
        step.AssignTenant(tenant);

        Assert.Equal((true, false, tenant), (strategy.IsActive, strategy.IsDefault, strategy.TenantId));
        Assert.Equal((CreditDunningChannels.Email, 0m, false, tenant), (step.Channel, step.FeeAmount, step.Escalates, step.TenantId));
        Assert.Equal(["email", "letter", "phone", "registered_letter", "legal"], CreditDunningChannels.All);
    }

    [Fact]
    public void Form_RequiresANameAndSteps()
    {
        Assert.Equal(["name", "steps"], Fields(Validate(new CreateDunningStrategyCommand())));
        Assert.Equal(["steps"], Fields(Validate(Valid() with { Steps = new(null) })));
        Assert.Equal(["steps"], Fields(Validate(Valid() with { Steps = new([]) })));
        Assert.Equal(["steps"], Fields(Validate(Valid() with { Steps = new([.. Enumerable.Range(0, 21).Select(i => Step(days: i))]) })));
        Assert.Empty(Fields(Validate(Valid() with { Steps = new([.. Enumerable.Range(0, 20).Select(i => Step(days: i))]) })));
    }

    [Fact]
    public void Form_ChecksEachStep()
    {
        var bad = new DunningStepInput(new string('n', 121), 4000, "pigeon", new string('t', 121), -1m, null);
        var empty = new DunningStepInput(null, null, null, null, null, null);
        var low = new DunningStepInput("Low", -1, "email", null, 1_000_000_000m, true);

        Assert.Equal(
            ["steps.0.channel", "steps.0.days_after_due", "steps.0.fee_amount", "steps.0.name", "steps.0.template_key"],
            Fields(Validate(Valid() with { Steps = new([bad]) })));
        Assert.Equal(["steps.0.channel", "steps.0.days_after_due", "steps.0.name"], Fields(Validate(Valid() with { Steps = new([empty]) })));
        Assert.Equal(["steps.1.days_after_due", "steps.1.fee_amount"], Fields(Validate(Valid() with { Steps = new([Step(), low]) })));
        Assert.Equal(["description", "name"], Fields(Validate(Valid() with { Name = new(new string('n', 121)), Description = new(new string('d', 2001)) })));
        Assert.Empty(Fields(Validate(Valid() with { Steps = new([new DunningStepInput("Max", 3650, "legal", "t", 999_999_999m, true), new DunningStepInput("Zero", 3650, "email", null, 0m, null)]) })));
    }

    [Fact]
    public void Change_ChecksOnlyTheFieldsThatAreSent()
    {
        Assert.Empty(Fields(Validate(new UpdateDunningStrategyCommand())));
        Assert.Empty(Fields(Validate(new UpdateDunningStrategyCommand { Description = new(null) })));
        Assert.Equal(["name", "steps"], Fields(Validate(new UpdateDunningStrategyCommand { Name = new(null), Steps = new(null) })));
        Assert.Equal(["steps.0.name"], Fields(Validate(new UpdateDunningStrategyCommand { Steps = new([Step(name: null)]) })));
        Assert.Throws<ArgumentNullException>(() => DunningStrategyRules.Check([], null!, Presence.Required));
    }

    [Fact]
    public void Steps_MustNotGoBackInTime()
    {
        DunningStrategyRules.EnsureOrdered([Step(days: 0), Step(days: 0), Step(days: 7)]);
        DunningStrategyRules.EnsureOrdered([]);

        var error = Assert.Throws<FieldRuleViolationException>(() => DunningStrategyRules.EnsureOrdered([Step(days: 5), Step(days: 9), Step(days: 8)]));

        Assert.Equal(("credit_management_strategy_days_order", "steps.2.days_after_due"), (error.Code, error.Field));
        Assert.Throws<ArgumentNullException>(() => DunningStrategyRules.EnsureOrdered(null!));
    }

    [Fact]
    public void Steps_AreNumberedByTheirPosition()
    {
        var strategy = new CreditDunningStrategy { Name = "S" };

        var built = DunningStrategyRules.BuildSteps(strategy, [Step(name: "A", days: 2, fee: 1.005m), new DunningStepInput(null, null, null, "t", null, true)]);

        Assert.Equal([1, 2], built.Select(s => s.StepOrder));
        Assert.All(built, step => Assert.Equal(strategy.Id, step.StrategyId));
        Assert.Equal(("A", 2, "email", 1.01m, false), (built[0].Name, built[0].DaysAfterDue, built[0].Channel, built[0].FeeAmount, built[0].Escalates));
        Assert.Equal((string.Empty, 0, "email", "t", 0m, true), (built[1].Name, built[1].DaysAfterDue, built[1].Channel, built[1].TemplateKey, built[1].FeeAmount, built[1].Escalates));
        Assert.Throws<ArgumentNullException>(() => DunningStrategyRules.BuildSteps(null!, []));
        Assert.Throws<ArgumentNullException>(() => DunningStrategyRules.BuildSteps(strategy, null!));
    }

    [Fact]
    public void MappingProfile_MapsStrategiesAndSteps()
    {
        var mapper = new MapperConfiguration(cfg => cfg.AddProfile<CreditManagementMappingProfile>(), NullLoggerFactory.Instance).CreateMapper();
        var strategy = new CreditDunningStrategy { Name = "Main", IsDefault = true };
        var step = new CreditDunningStep { StrategyId = strategy.Id, StepOrder = 2, Name = "Call", DaysAfterDue = 9, Channel = "phone", FeeAmount = 5m };

        var strategyDto = mapper.Map<DunningStrategyDto>(strategy);
        var stepDto = mapper.Map<DunningStepDto>(step);

        Assert.Equal(("Main", true, true), (strategyDto.Name, strategyDto.IsDefault, strategyDto.IsActive));
        Assert.Empty(strategyDto.Steps);
        Assert.Equal((2, "Call", 9, "phone", 5m), (stepDto.StepOrder, stepDto.Name, stepDto.DaysAfterDue, stepDto.Channel, stepDto.FeeAmount));
    }

    [Fact]
    public async Task Registration_AddsTheDunningServices_AndNoStrategyIsInUseYet()
    {
        var services = new ServiceCollection();

        var returned = services.AddCreditDunning();
        var usage = new NoDunningStrategyUsage();

        Assert.Same(services, returned);
        Assert.Contains(services, d => d.ServiceType == typeof(IDunningStrategyUsage) && d.ImplementationType == typeof(NoDunningStrategyUsage));
        Assert.Contains(services, d => d.ServiceType == typeof(DunningStrategyPresenter));
        Assert.Contains(services, d => d.ServiceType == typeof(DunningDefaultKeeper));
        Assert.Throws<ArgumentNullException>(() => CreditDunningRegistration.AddCreditDunning(null!));
        Assert.False(await usage.HasOpenCasesAsync(Guid.NewGuid(), startedOnly: true, CancellationToken.None));
        Assert.False(await usage.HasOpenCasesAsync(Guid.NewGuid(), startedOnly: false, CancellationToken.None));
    }

    [Fact]
    public async Task Update_RefusesNewStepsWhileAStartedCaseWorksWithTheStrategy()
    {
        var strategy = new CreditDunningStrategy { Name = "Main", IsDefault = true };
        var usage = new Mock<IDunningStrategyUsage>();
        _ = usage.Setup(u => u.HasOpenCasesAsync(strategy.Id, true, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var handler = UpdateHandler(strategy, usage.Object);

        var withSteps = await Assert.ThrowsAsync<FieldRuleViolationException>(() => handler.Handle(new UpdateDunningStrategyCommand { Id = strategy.Id, Steps = new([Step()]) }, CancellationToken.None));
        var renamed = await handler.Handle(new UpdateDunningStrategyCommand { Id = strategy.Id, Name = new("Renamed") }, CancellationToken.None);

        Assert.Equal(("credit_management_strategy_in_use", "steps"), (withSteps.Code, withSteps.Field));
        Assert.Equal("Renamed", renamed.Name);
        usage.Verify(u => u.HasOpenCasesAsync(strategy.Id, true, It.IsAny<CancellationToken>()), Times.Once);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Delete_RefusesAStrategyAnOpenCaseWorksWith()
    {
        var strategy = new CreditDunningStrategy { Name = "Main" };
        var strategies = Repository([strategy]);
        var steps = Repository<CreditDunningStep>([]);
        var usage = new Mock<IDunningStrategyUsage>();
        _ = usage.Setup(u => u.HasOpenCasesAsync(strategy.Id, false, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var unitOfWork = new Mock<IUnitOfWork>();
        var handler = new DeleteDunningStrategyCommandHandler(strategies.Object, steps.Object, usage.Object, unitOfWork.Object);

        var error = await Assert.ThrowsAsync<FieldRuleViolationException>(() => handler.Handle(new DeleteDunningStrategyCommand(strategy.Id), CancellationToken.None));

        Assert.Equal(("credit_management_strategy_in_use", "strategy"), (error.Code, error.Field));
        strategies.Verify(r => r.Remove(It.IsAny<CreditDunningStrategy>()), Times.Never);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    private static UpdateDunningStrategyCommandHandler UpdateHandler(CreditDunningStrategy strategy, IDunningStrategyUsage usage)
    {
        var strategies = Repository([strategy]);
        var steps = Repository<CreditDunningStep>([]);
        var mapper = new MapperConfiguration(cfg => cfg.AddProfile<CreditManagementMappingProfile>(), NullLoggerFactory.Instance).CreateMapper();
        return new UpdateDunningStrategyCommandHandler(
            strategies.Object,
            steps.Object,
            new DunningDefaultKeeper(strategies.Object),
            usage,
            new Mock<IUnitOfWork>().Object,
            new DunningStrategyPresenter(steps.Object, mapper));
    }

    private static IReadOnlyList<T> Filter<T>(List<T> rows, Expression<Func<T, bool>>? predicate) =>
        predicate is null ? [.. rows] : [.. rows.Where(predicate.Compile())];

    private static Mock<IRepository<T>> Repository<T>(List<T> rows)
        where T : class, FatturaFacile.Domain.Primitives.IEntity
    {
        var repository = new Mock<IRepository<T>>();
        _ = repository
            .Setup(r => r.ListAsync(It.IsAny<Expression<Func<T, bool>>?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Expression<Func<T, bool>>? predicate, CancellationToken _) => Filter(rows, predicate));
        _ = repository
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Guid id, CancellationToken _) => rows.FirstOrDefault(row => row.Id == id));
        return repository;
    }

    private static ValidationResult Validate<T>(T command)
        where T : class =>
        command switch
        {
            CreateDunningStrategyCommand create => new CreateDunningStrategyCommandValidator().Validate(create),
            UpdateDunningStrategyCommand update => new UpdateDunningStrategyCommandValidator().Validate(update),
            _ => throw new InvalidOperationException("Unknown command."),
        };

    private static List<string> Fields(ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private static CreateDunningStrategyCommand Valid() => new() { Name = new("Standard"), Steps = new([Step()]) };

    private static DunningStepInput Step(string? name = "Reminder", int days = 0, decimal? fee = null) => new(name, days, "email", null, fee, false);
}

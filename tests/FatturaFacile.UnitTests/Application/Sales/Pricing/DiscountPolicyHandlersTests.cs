// <copyright file="DiscountPolicyHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Pricing;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Pricing;

public sealed class DiscountPolicyHandlersTests
{
    private readonly ManagerKit _kit = ManagerKit.Manager();
    private readonly InMemoryRepository<DiscountPolicy> _policies = new();
    private readonly InMemoryRepository<DiscountPolicyRule> _rules = new();

    [Fact]
    public async Task Save_CreatesAPolicyWithItsRules()
    {
        var product = Guid.NewGuid();
        var command = new SaveDiscountPolicyCommand
        {
            Code = Set<string?>("SPRING"),
            Name = Set<string?>("Spring"),
            DiscountType = Set<string?>(DiscountTypes.Percentage),
            Value = Set<decimal?>(5m),
            MinOrderAmount = Set<decimal?>(100m),
            MinQuantity = Set<decimal?>(2m),
            ValidFrom = Set<DateOnly?>(new DateOnly(2026, 1, 1)),
            ValidTo = Set<DateOnly?>(new DateOnly(2026, 2, 1)),
            IsActive = Set<bool?>(true),
            Priority = Set<int?>(3),
            IsStackable = Set<bool?>(false),
            AutoApply = Set<bool?>(true),
            Rules = Set<IReadOnlyList<DiscountPolicyRuleInput>?>([new DiscountPolicyRuleInput(product, null, null, 2m, 3m, null)]),
        };

        var dto = await SaveHandler().Handle(command, CancellationToken.None);

        var policy = Assert.Single(_policies.Added);
        Assert.Equal(_kit.TenantId, policy.TenantId);
        Assert.Equal(("SPRING", 5m, 3, false, true), (dto.Code, dto.Value, dto.Priority, dto.IsStackable, dto.AutoApply));
        Assert.Equal((100m, 2m), (dto.MinOrderAmount, dto.MinQuantity));
        var rule = Assert.Single(dto.Rules);
        Assert.Equal((product, 2m, 3m, 0m), (rule.ProductId, rule.MinThreshold, rule.DiscountPercent, rule.DiscountFixedAmount));
        _kit.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Save_CreatesAPolicyWithOnlyTheRequiredFields()
    {
        var command = new SaveDiscountPolicyCommand
        {
            Code = Set<string?>("A"),
            Name = Set<string?>("A"),
            DiscountType = Set<string?>(DiscountTypes.FixedAmount),
            Value = Set<decimal?>(1m),
        };

        var dto = await SaveHandler().Handle(command, CancellationToken.None);

        Assert.Equal((DiscountPolicy.DefaultPriority, true, false), (dto.Priority, dto.IsStackable, dto.AutoApply));
        Assert.Empty(dto.Rules);
    }

    [Fact]
    public async Task Save_UpdatesOnlyTheFieldsSuppliedAndReplacesTheRules()
    {
        var policy = AddPolicy("OLD");
        var stale = AddRule(policy);
        var contact = Guid.NewGuid();
        var command = new SaveDiscountPolicyCommand(policy.Id)
        {
            Name = Set<string?>("Renamed"),
            Value = Set<decimal?>(9m),
            MinOrderAmount = Set<decimal?>(10m),
            ValidTo = Set<DateOnly?>(new DateOnly(2026, 5, 1)),
            Priority = Set<int?>(7),
            ContactId = Set<Guid?>(contact),
            Rules = Set<IReadOnlyList<DiscountPolicyRuleInput>?>([new DiscountPolicyRuleInput(null, null, contact, null, null, 1m)]),
        };

        var dto = await SaveHandler().Handle(command, CancellationToken.None);

        Assert.Equal(("OLD", "Renamed", 9m, 7, contact), (dto.Code, dto.Name, dto.Value, dto.Priority, dto.ContactId));
        Assert.DoesNotContain(stale, _rules.Items);
        Assert.Equal(1m, Assert.Single(dto.Rules).DiscountFixedAmount);
    }

    [Fact]
    public async Task Save_UpdateKeepsTheStoredRulesWhenNoneAreSupplied()
    {
        var policy = AddPolicy("A");
        AddRule(policy);

        var dto = await SaveHandler().Handle(new SaveDiscountPolicyCommand(policy.Id) { Code = Set<string?>("B") }, CancellationToken.None);

        Assert.Equal("B", dto.Code);
        Assert.Single(dto.Rules);
    }

    [Fact]
    public async Task Save_UpdateWithoutAnyFieldChangesNothing()
    {
        var policy = AddPolicy("A");

        var dto = await SaveHandler().Handle(new SaveDiscountPolicyCommand(policy.Id), CancellationToken.None);

        Assert.Equal(("A", 10m), (dto.Code, dto.Value));
    }

    [Fact]
    public async Task Save_UpdateAcceptsTheRemainingFields()
    {
        var policy = AddPolicy("A");
        var command = new SaveDiscountPolicyCommand(policy.Id)
        {
            DiscountType = Set<string?>(DiscountTypes.FixedAmount),
            MinQuantity = Set<decimal?>(4m),
            ValidFrom = Set<DateOnly?>(new DateOnly(2026, 1, 1)),
            IsActive = Set<bool?>(false),
            IsStackable = Set<bool?>(false),
            AutoApply = Set<bool?>(true),
        };

        var dto = await SaveHandler().Handle(command, CancellationToken.None);

        Assert.Equal((DiscountTypes.FixedAmount, 4m, false, false, true), (dto.DiscountType, dto.MinQuantity, dto.IsActive, dto.IsStackable, dto.AutoApply));
    }

    [Fact]
    public async Task Save_OfAnUnknownPolicyIsNotFound() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => SaveHandler().Handle(new SaveDiscountPolicyCommand(Guid.NewGuid()), CancellationToken.None));

    [Fact]
    public async Task Save_IsRefusedToANonManager()
    {
        var handler = new SaveDiscountPolicyCommandHandler(_policies, _rules, ManagerKit.Viewer().Guard, _kit.Tenants.Object, _kit.UnitOfWork.Object, TestMapper.Create());

        await Assert.ThrowsAsync<ForbiddenAccessException>(() => handler.Handle(new SaveDiscountPolicyCommand(), CancellationToken.None));
    }

    [Fact]
    public async Task Save_RequiresACommand() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => SaveHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Delete_RemovesThePolicyAndItsRules()
    {
        var policy = AddPolicy("A");
        AddRule(policy);

        var deleted = await DeleteHandler(_kit).Handle(new DeleteDiscountPolicyCommand(policy.Id), CancellationToken.None);

        Assert.True(deleted);
        Assert.Empty(_policies.Items);
        Assert.Empty(_rules.Items);
    }

    [Fact]
    public async Task Delete_OfAnUnknownPolicyIsNotFound() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => DeleteHandler(_kit).Handle(new DeleteDiscountPolicyCommand(Guid.NewGuid()), CancellationToken.None));

    [Fact]
    public async Task Delete_IsRefusedToANonManager()
    {
        var policy = AddPolicy("A");

        await Assert.ThrowsAsync<ForbiddenAccessException>(() => DeleteHandler(ManagerKit.Viewer()).Handle(new DeleteDiscountPolicyCommand(policy.Id), CancellationToken.None));
        Assert.Single(_policies.Items);
    }

    [Fact]
    public async Task Delete_RequiresACommand() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => DeleteHandler(_kit).Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Get_ReturnsThePolicyWithItsRules()
    {
        var policy = AddPolicy("A");
        AddRule(policy);

        var dto = await new GetDiscountPolicyQueryHandler(_policies, _rules, TestMapper.Create()).Handle(new GetDiscountPolicyQuery(policy.Id), CancellationToken.None);

        Assert.Equal(("A", 1), (dto.Code, dto.Rules.Count));
    }

    [Fact]
    public async Task Get_OfAnUnknownPolicyIsNotFound() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() =>
            new GetDiscountPolicyQueryHandler(_policies, _rules, TestMapper.Create()).Handle(new GetDiscountPolicyQuery(Guid.NewGuid()), CancellationToken.None));

    [Fact]
    public async Task Get_RequiresAQuery() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() =>
            new GetDiscountPolicyQueryHandler(_policies, _rules, TestMapper.Create()).Handle(null!, CancellationToken.None));

    [Fact]
    public async Task List_OrdersByPriorityThenCodeWithTheRulesOfEach()
    {
        var late = AddPolicy("B", priority: 2);
        AddPolicy("C", priority: 1);
        AddPolicy("A", priority: 1);
        AddRule(late);
        var handler = new ListDiscountPoliciesQueryHandler(_policies, _rules, new FakeQueryExecutor(), TestMapper.Create());

        var list = await handler.Handle(new ListDiscountPoliciesQuery(), CancellationToken.None);

        Assert.Equal(["A", "C", "B"], list.Select(p => p.Code));
        Assert.Single(list[2].Rules);
    }

    [Fact]
    public async Task List_RequiresAQuery() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() =>
            new ListDiscountPoliciesQueryHandler(_policies, _rules, new FakeQueryExecutor(), TestMapper.Create()).Handle(null!, CancellationToken.None));

    [Fact]
    public void Projection_RequiresItsArguments()
    {
        var mapper = TestMapper.Create();
        var policy = new DiscountPolicy("A", "A");

        Assert.Throws<ArgumentNullException>(() => DiscountPolicyProjection.Assemble(null!, policy, []));
        Assert.Throws<ArgumentNullException>(() => DiscountPolicyProjection.Assemble(mapper, null!, []));
        Assert.Throws<ArgumentNullException>(() => DiscountPolicyProjection.Assemble(mapper, policy, null!));
    }

    private static Optional<T> Set<T>(T value) => new(value);

    private SaveDiscountPolicyCommandHandler SaveHandler() =>
        new(_policies, _rules, _kit.Guard, _kit.Tenants.Object, _kit.UnitOfWork.Object, TestMapper.Create());

    private DeleteDiscountPolicyCommandHandler DeleteHandler(ManagerKit kit) =>
        new(_policies, _rules, kit.Guard, kit.UnitOfWork.Object);

    private DiscountPolicy AddPolicy(string code, int priority = 1)
    {
        var policy = new DiscountPolicy(code, code);
        policy.SetDiscount(DiscountTypes.Percentage, 10m);
        policy.SetBehavior(true, priority, true, false);
        policy.AssignTenant(_kit.TenantId);
        _policies.Items.Add(policy);
        return policy;
    }

    private DiscountPolicyRule AddRule(DiscountPolicy policy)
    {
        var rule = new DiscountPolicyRule(policy.Id);
        rule.SetTargets(Guid.NewGuid(), null, null);
        rule.AssignTenant(_kit.TenantId);
        _rules.Items.Add(rule);
        return rule;
    }
}

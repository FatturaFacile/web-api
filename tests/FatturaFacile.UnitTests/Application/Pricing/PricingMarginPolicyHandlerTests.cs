// <copyright file="PricingMarginPolicyHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Application.Pricing.Common;
using FatturaFacile.Application.Pricing.History;
using FatturaFacile.Application.Pricing.MarginPolicies;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Pricing;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Pricing;

public sealed class PricingMarginPolicyHandlerTests
{
    private static readonly Guid Tenant = Guid.NewGuid();
    private readonly InMemoryRepository<MarginPolicy> _policies = new();
    private readonly Mock<ITenantProvider> _tenants = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    public PricingMarginPolicyHandlerTests()
    {
        _tenants.SetupGet(t => t.TenantId).Returns(Tenant);
    }

    [Fact]
    public async Task Save_WithoutId_CreatesThePolicy()
    {
        var scope = Guid.NewGuid();
        var command = new SaveMarginPolicyCommand
        {
            Scope = Set<string?>("PRODUCT"),
            ScopeId = Set<Guid?>(scope),
            MinMarginPercent = Set<decimal?>(-5.5m),
            CostBasis = Set<string?>("AVERAGE_COST"),
            BlockOnViolation = Set<bool?>(false),
            RequiresApprovalRole = Set<string?>("sales_manager"),
        };

        var dto = await SaveHandler().Handle(command, CancellationToken.None);

        var policy = Assert.Single(_policies.Added);
        Assert.Equal((Tenant, "PRODUCT", scope), (policy.TenantId, policy.Scope, policy.ScopeId));
        Assert.Equal((-5.5m, "AVERAGE_COST", false, "sales_manager"), (dto.MinMarginPercent, dto.CostBasis, dto.BlockOnViolation, dto.RequiresApprovalRole));
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Save_WithoutId_UsesTheDefaultEnforcement()
    {
        var command = new SaveMarginPolicyCommand { Scope = Set<string?>("GLOBAL"), MinMarginPercent = Set<decimal?>(20m) };

        var dto = await SaveHandler().Handle(command, CancellationToken.None);

        Assert.Equal(("LAST_PURCHASE_COST", true, null), (dto.CostBasis, dto.BlockOnViolation, dto.RequiresApprovalRole));
    }

    [Fact]
    public async Task Save_WithAnId_ChangesTheSuppliedFieldsOnly()
    {
        var policy = AddPolicy();
        var scope = Guid.NewGuid();

        var scoped = await SaveHandler().Handle(new SaveMarginPolicyCommand(policy.Id) { Scope = Set<string?>("CATEGORY"), ScopeId = Set<Guid?>(scope), MinMarginPercent = Set<decimal?>(12m) }, CancellationToken.None);
        var enforced = await SaveHandler().Handle(new SaveMarginPolicyCommand(policy.Id) { CostBasis = Set<string?>(null), BlockOnViolation = Set<bool?>(false), RequiresApprovalRole = Set<string?>("admin") }, CancellationToken.None);

        Assert.Equal(("CATEGORY", scope, 12m), (scoped.Scope, scoped.ScopeId, scoped.MinMarginPercent));
        Assert.Equal(("LAST_PURCHASE_COST", false, "admin", "CATEGORY"), (enforced.CostBasis, enforced.BlockOnViolation, enforced.RequiresApprovalRole, enforced.Scope));
        Assert.Equal(2, _policies.Updated.Count);
    }

    [Fact]
    public async Task Save_WithAnUnknownId_Fails()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => SaveHandler().Handle(new SaveMarginPolicyCommand(Guid.NewGuid()), CancellationToken.None));

        Assert.Equal(PricingErrors.MarginPolicyNotFound, error.Code);
        await Assert.ThrowsAsync<ArgumentNullException>(() => SaveHandler().Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Get_ReturnsThePolicy_OrFails()
    {
        var policy = AddPolicy();
        var handler = new GetMarginPolicyQueryHandler(_policies);

        var dto = await handler.Handle(new GetMarginPolicyQuery(policy.Id), CancellationToken.None);

        Assert.Equal((policy.Id, "GLOBAL"), (dto.Id, dto.Scope));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetMarginPolicyQuery(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Delete_RemovesThePolicy_OrFails()
    {
        var policy = AddPolicy();
        var handler = new DeleteMarginPolicyCommandHandler(_policies, _unitOfWork.Object);

        _ = await handler.Handle(new DeleteMarginPolicyCommand(policy.Id), CancellationToken.None);

        Assert.Empty(_policies.Items);
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new DeleteMarginPolicyCommand(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task List_FiltersByScopeAndScopedRecord()
    {
        var global = AddPolicy();
        var scoped = AddPolicy("PRODUCT", Guid.NewGuid());
        var handler = new ListMarginPoliciesQueryHandler(_policies, new GridQuery(new FakeQueryExecutor()));

        var all = await handler.Handle(new ListMarginPoliciesQuery(new GridRequest(), null, null), CancellationToken.None);
        var byScope = await handler.Handle(new ListMarginPoliciesQuery(new GridRequest(), "GLOBAL", null), CancellationToken.None);
        var byScopeId = await handler.Handle(new ListMarginPoliciesQuery(new GridRequest(), null, scoped.ScopeId), CancellationToken.None);
        var values = await handler.Handle(new ListMarginPoliciesQuery(new GridRequest { ValuesColumn = "scope" }, null, null), CancellationToken.None);

        Assert.Equal(2, all.Page!.Total);
        Assert.Equal(global.Id, Assert.Single(byScope.Page!.Items).Id);
        Assert.Equal(scoped.Id, Assert.Single(byScopeId.Page!.Items).Id);
        Assert.True(values.IsValues);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task HistoryList_ShowsTheNewestFirstWithTheAuthorsAndTheFilters()
    {
        var author = Guid.NewGuid();
        var users = new Mock<IUserDirectory>();
        users.Setup(u => u.FindAsync(author, It.IsAny<CancellationToken>())).ReturnsAsync(new UserInfo { Id = author, Name = "Mario Rossi", Email = "m@example.com", Locale = "it-CH" });
        var list = Guid.NewGuid();
        var item = Guid.NewGuid();
        var product = Guid.NewGuid();
        var older = History(list, item, product, author, new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc));
        var newer = History(list, item, product, author: null, new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Utc));
        var foreign = History(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), author, new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc));
        var rows = new InMemoryRepository<PriceListHistory>(older, newer, foreign);
        var handler = new ListPriceHistoryQueryHandler(rows, users.Object, new GridQuery(new FakeQueryExecutor()));

        var byList = await handler.Handle(new ListPriceHistoryQuery(new GridRequest(), list, null, null), CancellationToken.None);
        var byItem = await handler.Handle(new ListPriceHistoryQuery(new GridRequest(), null, item, null), CancellationToken.None);
        var byProduct = await handler.Handle(new ListPriceHistoryQuery(new GridRequest(), null, null, product), CancellationToken.None);
        var all = await handler.Handle(new ListPriceHistoryQuery(new GridRequest(), null, null, null), CancellationToken.None);
        var values = await handler.Handle(new ListPriceHistoryQuery(new GridRequest { ValuesColumn = "reason" }, null, null, null), CancellationToken.None);

        Assert.Equal([newer.Id, older.Id], [.. byList.Page!.Items.Select(h => h.Id)]);
        Assert.Null(byList.Page.Items[0].ChangedByName);
        Assert.Equal("Mario Rossi", byList.Page.Items[1].ChangedByName);
        Assert.Equal(2, byItem.Page!.Total);
        Assert.Equal(2, byProduct.Page!.Total);
        Assert.Equal(foreign.Id, all.Page!.Items[0].Id);
        Assert.True(values.IsValues);
        users.Verify(u => u.FindAsync(author, It.IsAny<CancellationToken>()), Times.Exactly(4));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    private static Optional<T> Set<T>(T value) => new(value);

    private static PriceListHistory History(Guid list, Guid item, Guid product, Guid? author, DateTime at) => new()
    {
        PriceListId = list,
        PriceListItemId = item,
        ProductId = product,
        ChangedByUserId = author,
        EffectiveAt = at,
        NewPrice = 1m,
    };

    private MarginPolicy AddPolicy(string scope = "GLOBAL", Guid? scopeId = null)
    {
        var policy = new MarginPolicy(scope, 10m);
        policy.SetScope(scope, scopeId);
        policy.AssignTenant(Tenant);
        _policies.Items.Add(policy);
        return policy;
    }

    private SaveMarginPolicyCommandHandler SaveHandler() => new(_policies, _tenants.Object, _unitOfWork.Object);
}

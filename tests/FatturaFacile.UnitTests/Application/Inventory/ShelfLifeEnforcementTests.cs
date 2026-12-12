// <copyright file="ShelfLifeEnforcementTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Inventory.ShelfLife;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Inventory;

public sealed class ShelfLifeEnforcementTests
{
    private static readonly DateOnly Today = new(2026, 6, 1);

    private readonly StockItem _item = new(Guid.CreateVersion7(), "SKU", "Item");
    private readonly Guid _tenant = Guid.CreateVersion7();
    private readonly Guid _operator = Guid.CreateVersion7();
    private readonly Mock<IAccountGateway> _accounts = new();

    [Theory]
    [InlineData(CustomerShelfLifeRule.ShipmentDate)]
    [InlineData(CustomerShelfLifeRule.OrderDate)]
    [InlineData(CustomerShelfLifeRule.DeliveryDate)]
    public void ReferenceDate_WithoutASalesOrder_IsTheDayOfTheShipment(string type)
    {
        var requirement = Requirement(ShelfLifeRequirement.RuleSource, 10, percent: null) with { ReferenceDateType = type };

        Assert.Equal(Today, ShelfLifeRuleResolver.ReferenceDate(requirement, order: null, Today));
    }

    [Fact]
    public void ExpiryFloor_OnlyARuleThatAsksForSomethingHasOne()
    {
        var rule = Requirement(ShelfLifeRequirement.RuleSource, 10, percent: null);

        Assert.Equal(Today.AddDays(10), ShelfLifeRuleResolver.ExpiryFloor(rule, _item, Today));
        Assert.Null(ShelfLifeRuleResolver.ExpiryFloor(rule with { MinResidualDays = null }, _item, Today));
        Assert.Null(ShelfLifeRuleResolver.ExpiryFloor(ShelfLifeRequirement.None, _item, Today));
    }

    [Fact]
    public async Task Resolve_WithoutCustomerOrChannel_UsesTheDefaultsOfTheItem()
    {
        var resolver = new ShelfLifeRuleResolver(new InMemoryRepository<CustomerShelfLifeRule>());

        var none = await resolver.ResolveAsync(_item, customerId: null, salesChannel: null, CancellationToken.None);
        _item.SetPickingRules(pickingStrategy: null, shelfLifeTrackingMode: null, 15, expiryBasis: null);
        var fromItem = await resolver.ResolveAsync(_item, customerId: null, salesChannel: null, CancellationToken.None);

        Assert.Equal(ShelfLifeRequirement.NoSource, none.Source);
        Assert.Equal((ShelfLifeRequirement.ItemDefaultSource, 15), (fromItem.Source, fromItem.MinResidualDays));
    }

    [Fact]
    public async Task Resolve_PrefersTheMostSpecificActiveRuleOfTheCustomerOrChannel()
    {
        var customer = Guid.CreateVersion7();
        var generic = Rule(customerId: null, "B2B", itemId: null, days: 5);
        var specific = Rule(customer, salesChannel: null, _item.Id, days: 40);
        var other = Rule(Guid.CreateVersion7(), salesChannel: null, itemId: null, days: 99);
        var resolver = new ShelfLifeRuleResolver(new InMemoryRepository<CustomerShelfLifeRule>(generic, specific, other));

        var byCustomer = await resolver.ResolveAsync(_item, customer, "B2B", CancellationToken.None);
        var byChannel = await resolver.ResolveAsync(_item, customerId: null, "B2B", CancellationToken.None);
        var unmatched = await resolver.ResolveAsync(_item, customerId: null, "GDO", CancellationToken.None);

        Assert.Equal((specific.Id, 40), (byCustomer.RuleId, byCustomer.MinResidualDays));
        Assert.Equal((generic.Id, 5), (byChannel.RuleId, byChannel.MinResidualDays));
        Assert.Equal(ShelfLifeRequirement.NoSource, unmatched.Source);
    }

    [Fact]
    public async Task Authorize_AcceptsTheOperatorOrASupervisorWhoHoldsThePermission()
    {
        var supervisor = Guid.CreateVersion7();
        _accounts.Setup(a => a.FindByIdAsync(supervisor, It.IsAny<CancellationToken>())).ReturnsAsync(new AccountInfo { Id = supervisor, Email = "boss@example.test", Name = "Boss", Locale = "en" });
        _accounts.Setup(a => a.CheckPasswordAsync(supervisor, "right", It.IsAny<CancellationToken>())).ReturnsAsync(value: true);
        var authorizer = Authorizer(Member(_operator, TenantRoles.Owner), Member(supervisor, TenantRoles.Admin));

        Assert.Equal(_operator, await authorizer.AuthorizeAsync(Override(authorizerId: null, password: null), CancellationToken.None));
        Assert.Equal(supervisor, await authorizer.AuthorizeAsync(Override(supervisor, "right"), CancellationToken.None));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("wrong")]
    public async Task Authorize_RefusesASupervisorWithoutTheRightPassword(string? password)
    {
        var supervisor = Guid.CreateVersion7();
        _accounts.Setup(a => a.FindByIdAsync(supervisor, It.IsAny<CancellationToken>())).ReturnsAsync(new AccountInfo { Id = supervisor, Email = "boss@example.test", Name = "Boss", Locale = "en" });
        var authorizer = Authorizer(Member(supervisor, TenantRoles.Owner));

        var error = await Assert.ThrowsAsync<ShelfLifeViolationException>(() => authorizer.AuthorizeAsync(Override(supervisor, password), CancellationToken.None));

        Assert.Equal((403, ShelfLifeViolationException.NotAuthorizedCode), (error.Status, error.Code));
    }

    [Fact]
    public async Task Authorize_RefusesAnOperatorWithoutThePermission()
    {
        var authorizer = Authorizer(Member(_operator, TenantRoles.Member));

        _ = await Assert.ThrowsAsync<ShelfLifeViolationException>(() => authorizer.AuthorizeAsync(Override(_operator, password: null), CancellationToken.None));
    }

    [Fact]
    public void ViolationExceptions_CarryTheStatusSeverityAndPayload()
    {
        var evaluation = new PickShelfLifeEvaluation(
            CustomerShelfLifeRule.HardBlock,
            [],
            SelectedLot: null,
            RecommendedLot: null,
            ShelfLifeRequirement.None,
            new PickShelfLifeContextDto(SalesOrderId: null, CustomerId: null, SalesChannel: null, Today));

        var blocked = ShelfLifeViolationException.Blocked(evaluation);
        var confirm = ShelfLifeViolationException.ConfirmationRequired(evaluation);
        var plain = new ShelfLifeViolationException();
        var message = new ShelfLifeViolationException("m");
        var caused = new ShelfLifeViolationException("m", innerException: null);

        Assert.Equal((422, CustomerShelfLifeRule.HardBlock), (blocked.Status, blocked.Severity));
        Assert.Equal((409, CustomerShelfLifeRule.WarnWithOverride), (confirm.Status, confirm.Severity));
        Assert.Contains("violations", blocked.Payload.Keys);
        Assert.All([plain, message, caused], e => Assert.Equal(422, e.Status));
    }

    private static ShelfLifeRequirement Requirement(string source, int? days, decimal? percent) =>
        new(source, RuleId: null, days, percent, CustomerShelfLifeRule.WarnWithOverride, CustomerShelfLifeRule.ShipmentDate);

    private static CustomerShelfLifeRule Rule(Guid? customerId, string? salesChannel, Guid? itemId, int days)
    {
        var rule = new CustomerShelfLifeRule();
        rule.ApplyTo(customerId, salesChannel);
        rule.Narrow(itemId, stockItemCategoryId: null);
        rule.Require(days, percent: null);
        return rule;
    }

    private static ShelfLifeOverrideInput Override(Guid? authorizerId, string? password) =>
        new("manager_exception", "notes", authorizerId, password);

    private TenantMembership Member(Guid userId, string role) => new(_tenant, userId, role);

    private ShelfLifeOverrideAuthorizer Authorizer(params TenantMembership[] memberships)
    {
        var currentUser = new Mock<ICurrentUserService>();
        currentUser.SetupGet(u => u.UserId).Returns(_operator);
        var tenants = new Mock<ITenantProvider>();
        tenants.SetupGet(t => t.TenantId).Returns(_tenant);
        var access = new InventoryManagerAccess(new InMemoryRepository<TenantMembership>(memberships), currentUser.Object, tenants.Object);
        return new ShelfLifeOverrideAuthorizer(access, _accounts.Object, currentUser.Object);
    }
}

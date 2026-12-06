// <copyright file="DetermineSalesPriceQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sales.Pricing;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;
using MediatR;

namespace FatturaFacile.UnitTests.Application.Sales.Pricing;

public sealed class DetermineSalesPriceQueryHandlerTests
{
    private static readonly DateOnly Today = new(2026, 6, 15);
    private readonly Guid _product = Guid.NewGuid();
    private readonly Mock<ISender> _sender = new();
    private readonly Mock<ITenantCalendar> _calendar = new();
    private readonly InMemoryRepository<DiscountPolicy> _policies = new();
    private readonly InMemoryRepository<DiscountPolicyRule> _rules = new();
    private ResolvePriceQuery? _sent;

    public DetermineSalesPriceQueryHandlerTests()
    {
        _calendar.Setup(c => c.TodayAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Today);
        Resolve(new ResolvedPriceDto(_product, null, null, 1m, Today, null, null, null, null));
    }

    [Fact]
    public async Task Handle_RequiresAQuery() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_ReportsAProductNoListPricesAsPriceZeroWithoutSource()
    {
        var dto = await Handler().Handle(Query(), CancellationToken.None);

        Assert.Equal((0m, DetermineSalesPriceQueryHandler.SourceNone, 0m), (dto.ListPrice, dto.PriceSource, dto.UnitPrice));
        Assert.Null(dto.PriceListId);
        Assert.Equal(1m, _sent!.Quantity.Value);
        Assert.Equal(Today.ToDateTime(TimeOnly.MinValue), _sent.Date.Value);
    }

    [Fact]
    public async Task Handle_TakesTheListPriceFromTheCatalogAndPassesTheRequestOn()
    {
        var (list, contact) = (Guid.NewGuid(), Guid.NewGuid());
        Resolve(new ResolvedPriceDto(_product, list, "EUR", 3m, new DateOnly(2026, 1, 2), 50m, null, null, 40m));
        var query = Query() with
        {
            ContactId = new Optional<Guid?>(contact),
            Quantity = new Optional<decimal?>(3m),
            Date = new Optional<DateOnly?>(new DateOnly(2026, 1, 2)),
            PriceListId = new Optional<Guid?>(list),
        };

        var dto = await Handler().Handle(query, CancellationToken.None);

        Assert.Equal((40m, DetermineSalesPriceQueryHandler.SourcePriceList, list), (dto.ListPrice, dto.PriceSource, dto.PriceListId));
        Assert.Equal((contact, list, 3m), (_sent!.ContactId.Value, _sent.PriceListId.Value, _sent.Quantity.Value));
        Assert.Equal(new DateTime(2026, 1, 2), _sent.Date.Value);
    }

    [Fact]
    public async Task Handle_AppliesTheAutoApplyPoliciesInForceWithTheirRules()
    {
        Resolve(new ResolvedPriceDto(_product, null, "EUR", 1m, Today, 100m, null, null, 100m));
        var live = Policy("LIVE", autoApply: true);
        var rule = new DiscountPolicyRule(live.Id);
        rule.SetTargets(_product, null, null);
        rule.SetDiscount(0m, 5m, 0m);
        _rules.Items.Add(rule);
        Policy("MANUAL", autoApply: false);
        Policy("OFF", autoApply: true).SetBehavior(false, 1, true, true);
        Policy("EXPIRED", autoApply: true).SetValidity(null, Today.AddDays(-1));
        Policy("FUTURE", autoApply: true).SetValidity(Today.AddDays(1), null);
        Policy("OTHER", autoApply: true).LimitToContact(Guid.NewGuid());

        var dto = await Handler().Handle(Query(), CancellationToken.None);

        Assert.Equal(["LIVE"], dto.AppliedDiscounts.Select(d => d.Code));
        Assert.Equal((15m, 85m), (dto.DiscountPercentage, dto.NetUnitPrice));
    }

    [Fact]
    public async Task Handle_AppliesThePolicyNamedAndThePoliciesOfTheCustomer()
    {
        Resolve(new ResolvedPriceDto(_product, null, "EUR", 1m, Today, 100m, null, null, 100m));
        var contact = Guid.NewGuid();
        var named = Policy("NAMED", autoApply: false);
        Policy("MINE", autoApply: true).LimitToContact(contact);
        var query = Query() with
        {
            ContactId = new Optional<Guid?>(contact),
            DiscountPolicyId = new Optional<Guid?>(named.Id),
            OrderAmount = new Optional<decimal?>(10m),
        };

        var dto = await Handler().Handle(query, CancellationToken.None);

        Assert.Equal(["MINE", "NAMED"], dto.AppliedDiscounts.Select(d => d.Code).Order(StringComparer.Ordinal));
        Assert.Contains(dto.AppliedDiscounts, d => d.Explicit);
    }

    private DetermineSalesPriceQuery Query() => new() { ProductId = new Optional<Guid?>(_product) };

    private DiscountPolicy Policy(string code, bool autoApply)
    {
        var policy = new DiscountPolicy(code, code);
        policy.SetDiscount(DiscountTypes.Percentage, 10m);
        policy.SetBehavior(true, 1, true, autoApply);
        _policies.Items.Add(policy);
        return policy;
    }

    private void Resolve(ResolvedPriceDto answer) =>
        _sender
            .Setup(s => s.Send(It.IsAny<IRequest<ResolvedPriceDto>>(), It.IsAny<CancellationToken>()))
            .Callback((IRequest<ResolvedPriceDto> request, CancellationToken _) => _sent = (ResolvePriceQuery)request)
            .ReturnsAsync(answer);

    private DetermineSalesPriceQueryHandler Handler() =>
        new(_sender.Object, _policies, _rules, new FakeQueryExecutor(), _calendar.Object);
}

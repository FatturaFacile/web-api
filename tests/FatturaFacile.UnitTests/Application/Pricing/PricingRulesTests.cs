// <copyright file="PricingRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Pricing.Common;
using FatturaFacile.Application.Pricing.History;
using FatturaFacile.Application.Pricing.Items;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Pricing;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Pricing;

public sealed class PricingRulesTests
{
    [Theory]
    [InlineData("10", true)]
    [InlineData("10,5+5", true)]
    [InlineData(" 10 + 5 ", true)]
    [InlineData("a", false)]
    [InlineData("10+", false)]
    public void Cascade_AcceptsNumbersSeparatedByAPlus(string cascade, bool valid)
    {
        var failures = new List<ValidationFailure>();

        PricingRules.Cascade(failures, "discount_cascade", new Optional<string?>(cascade));

        Assert.Equal(valid, failures.Count == 0);
    }

    [Fact]
    public void Cascade_IgnoresAbsentOrNullAndRefusesALongText()
    {
        var failures = new List<ValidationFailure>();

        PricingRules.Cascade(failures, "discount_cascade", default);
        PricingRules.Cascade(failures, "discount_cascade", new Optional<string?>(null));
        PricingRules.Cascade(failures, "discount_cascade", new Optional<string?>(new string('1', 121)));

        Assert.Equal("The discount cascade field must not be greater than 120 characters.", Assert.Single(failures).ErrorMessage);
        Assert.Throws<ArgumentNullException>(() => PricingRules.Cascade(null!, "x", default));
    }

    [Fact]
    public void NormalizeCascade_TurnsDecimalCommasIntoPoints()
    {
        Assert.Equal("10.5+5", PricingRules.NormalizeCascade("10,5+5"));
        Assert.Equal("10.5", PricingRules.NormalizeCascade(new Optional<string?>("10,5")));
        Assert.Null(PricingRules.NormalizeCascade(new Optional<string?>(null)));
        Assert.Null(PricingRules.NormalizeCascade(default(Optional<string?>)));
        Assert.Throws<ArgumentNullException>(() => PricingRules.NormalizeCascade(null!));
    }

    [Fact]
    public void Window_RequiresAStartForAnEnd_AndNotBefore()
    {
        var failures = new List<ValidationFailure>();
        var day = new Optional<DateOnly?>(new DateOnly(2026, 5, 1));

        PricingRules.Window(failures, default, default);
        PricingRules.Window(failures, day, new Optional<DateOnly?>(new DateOnly(2026, 5, 1)));
        Assert.Empty(failures);
        PricingRules.Window(failures, default, day);
        PricingRules.Window(failures, day, new Optional<DateOnly?>(new DateOnly(2026, 4, 1)));

        Assert.Equal(2, failures.Count);
        Assert.Throws<ArgumentNullException>(() => PricingRules.Window(null!, default, default));
    }

    [Fact]
    public void Currency_NeedsExactlyThreeCharactersWhenRequired()
    {
        var failures = new List<ValidationFailure>();

        PricingRules.Currency(failures, "currency", new Optional<string?>("CHF"), Presence.Required);
        PricingRules.Currency(failures, "currency", default, Presence.Optional);
        Assert.Empty(failures);
        PricingRules.Currency(failures, "currency", default, Presence.Required);
        PricingRules.Currency(failures, "currency", new Optional<string?>("CH"), Presence.Required);
        PricingRules.Currency(failures, "currency", new Optional<string?>("CHFF"), Presence.Required);

        Assert.Equal(["The currency field is required.", "The currency field must be 3 characters.", "The currency field must not be greater than 3 characters."], failures.Select(f => f.ErrorMessage));
        Assert.Throws<ArgumentNullException>(() => PricingRules.Currency(null!, "x", default, Presence.Optional));
    }

    [Fact]
    public void Applier_WritesOnlyTheNamedFields()
    {
        var item = new PriceListItem(Guid.NewGuid(), tenantId: null, Guid.NewGuid(), 5m);
        item.SetQuantityRange(2m, 10m);
        var product = Guid.NewGuid();

        PriceListItemApplier.Apply(item, new PriceListItemFields { ProductId = new Optional<Guid?>(product) });
        PriceListItemApplier.Apply(item, new PriceListItemFields());
        PriceListItemApplier.Apply(item, new PriceListItemFields { MaxQuantity = new Optional<decimal?>(null), DiscountMode = new Optional<string?>("ADDITIVE") });

        Assert.Equal((product, 5m, 2m, null, "ADDITIVE"), (item.ProductId, item.Price, item.MinQuantity, item.MaxQuantity, item.DiscountMode));
        Assert.Throws<ArgumentNullException>(() => PriceListItemApplier.Apply(null!, new PriceListItemFields()));
        Assert.Throws<ArgumentNullException>(() => PriceListItemApplier.Apply(item, null!));
    }

    [Fact]
    public void Snapshots_CompareThePriceAndTheDiscount()
    {
        var item = new PriceListItem(Guid.NewGuid(), tenantId: null, Guid.NewGuid(), 5m);
        var special = new CustomerSpecialPrice(Guid.NewGuid(), Guid.NewGuid(), "CHF");
        special.SetFixedPrice(5m);

        Assert.Equal(PriceSnapshot.Of(item), PriceSnapshot.Of(special));
        item.SetDiscount("5", null);
        Assert.NotEqual(PriceSnapshot.Of(item), PriceSnapshot.Of(special));
        Assert.Throws<ArgumentNullException>(() => PriceSnapshot.Of((PriceListItem)null!));
        Assert.Throws<ArgumentNullException>(() => PriceSnapshot.Of((CustomerSpecialPrice)null!));
    }

    [Fact]
    public async Task Recorder_RefusesNullArguments()
    {
        var recorder = new PriceHistoryRecorder(new InMemoryRepository<PriceListHistory>(), Mock.Of<ICurrentUserService>(), Mock.Of<IDateTimeProvider>());
        var item = new PriceListItem(Guid.NewGuid(), tenantId: null, Guid.NewGuid(), 5m);
        var special = new CustomerSpecialPrice(Guid.NewGuid(), Guid.NewGuid(), "CHF");
        var snapshot = PriceSnapshot.Of(item);

        await Assert.ThrowsAsync<ArgumentNullException>(() => recorder.ItemCreatedAsync(null!, null, default));
        await Assert.ThrowsAsync<ArgumentNullException>(() => recorder.ItemUpdatedAsync(null!, snapshot, null, default));
        await Assert.ThrowsAsync<ArgumentNullException>(() => recorder.ItemUpdatedAsync(item, null!, null, default));
        await Assert.ThrowsAsync<ArgumentNullException>(() => recorder.ItemDeletedAsync(null!, null, default));
        await Assert.ThrowsAsync<ArgumentNullException>(() => recorder.SpecialCreatedAsync(null!, null, default));
        await Assert.ThrowsAsync<ArgumentNullException>(() => recorder.SpecialUpdatedAsync(null!, snapshot, null, default));
        await Assert.ThrowsAsync<ArgumentNullException>(() => recorder.SpecialUpdatedAsync(special, null!, null, default));
        await Assert.ThrowsAsync<ArgumentNullException>(() => recorder.SpecialDeletedAsync(null!, default));
    }

    [Fact]
    public void Errors_AreNotFoundErrorsWithStableCodes()
    {
        Assert.Equal("price_list_item_not_found", PricingErrors.Item().Code);
        Assert.Equal("special_price_not_found", PricingErrors.SpecialPrice().Code);
        Assert.Equal("margin_policy_not_found", PricingErrors.MarginPolicy().Code);
    }
}

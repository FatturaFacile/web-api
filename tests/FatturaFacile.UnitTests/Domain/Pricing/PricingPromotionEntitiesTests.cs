// <copyright file="PricingPromotionEntitiesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Pricing;

namespace FatturaFacile.UnitTests.Domain.Pricing;

public sealed class PricingPromotionEntitiesTests
{
    private static readonly DateOnly Day = new(2026, 6, 15);

    [Fact]
    public void Promotion_StartsActiveAndNotStackable()
    {
        var promotion = new Promotion(" SUMMER ", "Summer", "BUY_X_GET_Y", "{}");

        Assert.Equal(("SUMMER", "Summer", "BUY_X_GET_Y", "{}", true, false), (promotion.Code, promotion.Name, promotion.Type, promotion.Rules, promotion.IsActive, promotion.IsStackable));
        Assert.Null(promotion.TenantId);
        Assert.True(promotion.IsValidOn(Day));
    }

    [Fact]
    public void Promotion_RefusesAnUnknownTypeEmptyRulesAndLongTexts()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Promotion("C", "N", "NOPE", "{}"));
        Assert.Throws<ArgumentException>(() => new Promotion("C", "N", "FREE_GIFT", " "));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Promotion(new string('c', 41), "N", "FREE_GIFT", "{}"));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Promotion("C", new string('n', 161), "FREE_GIFT", "{}"));
    }

    [Fact]
    public void Promotion_ChangesItsDescriptionRewardFlagsAndTenant()
    {
        var promotion = new Promotion("C", "N", "FREE_GIFT", "{}");
        var tenant = Guid.NewGuid();

        promotion.AssignTenant(tenant);
        promotion.Describe("D", "Other");
        promotion.SetReward("CART_VALUE_TIER", /*lang=json,strict*/ """{"tiers":[]}""");
        promotion.SetFlags(stackable: true, active: false);

        Assert.Equal((tenant, "D", "Other", "CART_VALUE_TIER", /*lang=json,strict*/ """{"tiers":[]}""", true, false), (promotion.TenantId, promotion.Code, promotion.Name, promotion.Type, promotion.Rules, promotion.IsStackable, promotion.IsActive));
        Assert.Throws<ArgumentOutOfRangeException>(() => promotion.SetReward("NOPE", "{}"));
        Assert.Throws<ArgumentException>(() => promotion.SetReward("FREE_GIFT", string.Empty));
    }

    [Fact]
    public void Promotion_IsValidOnlyInsideItsWindowWhileActive()
    {
        var promotion = new Promotion("C", "N", "FREE_GIFT", "{}");
        promotion.SetValidity(Day, Day.AddDays(10));

        Assert.False(promotion.IsValidOn(Day.AddDays(-1)));
        Assert.True(promotion.IsValidOn(Day));
        Assert.True(promotion.IsValidOn(Day.AddDays(10)));
        Assert.False(promotion.IsValidOn(Day.AddDays(11)));

        promotion.SetFlags(stackable: false, active: false);
        Assert.False(promotion.IsValidOn(Day));
    }

    [Fact]
    public void Promotion_RefusesAWindowThatEndsBeforeItStarts()
    {
        var promotion = new Promotion("C", "N", "FREE_GIFT", "{}");

        var error = Assert.Throws<BusinessRuleViolationException>(() => promotion.SetValidity(Day, Day.AddDays(-1)));

        Assert.Equal(Promotion.InvalidValidityCode, error.Code);
        promotion.SetValidity(null, Day);
        promotion.SetValidity(Day, null);
        Assert.Equal((Day, null), (promotion.ValidFrom, promotion.ValidTo));
    }

    [Fact]
    public void MarginOverrideApproval_KeepsWhatWasApproved()
    {
        var document = Guid.NewGuid();
        var user = Guid.NewGuid();
        var at = new DateTime(2026, 6, 15, 10, 0, 0, DateTimeKind.Utc);
        var approval = new MarginOverrideApproval("sales_order", document, 12.5m, 20m, user, at);
        var tenant = Guid.NewGuid();

        approval.AssignTenant(tenant);
        approval.SetNotes("  Strategic customer ");

        Assert.Equal(("sales_order", document, 12.5m, 20m, user, at, tenant, "Strategic customer"), (approval.DocumentType, approval.DocumentId, approval.CalculatedMarginPercent, approval.ThresholdPercent, approval.ApprovedByUserId, approval.ApprovedAt, approval.TenantId, approval.Notes));
        approval.SetNotes(null);
        Assert.Null(approval.Notes);
        Assert.Throws<ArgumentOutOfRangeException>(() => approval.SetNotes(new string('n', 2001)));
    }

    [Fact]
    public void MarginOverrideApproval_RefusesAnUnknownDocumentType() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new MarginOverrideApproval("invoice", Guid.NewGuid(), 1m, 2m, Guid.NewGuid(), DateTime.UtcNow));

    [Fact]
    public void TheCatalogsOfValuesKnowTheirMembers()
    {
        Assert.Equal(["BUY_X_GET_Y", "FREE_GIFT", "BUNDLE_DISCOUNT", "CART_VALUE_TIER"], PromotionTypes.All);
        Assert.True(PromotionTypes.IsValid("FREE_GIFT"));
        Assert.False(PromotionTypes.IsValid("free_gift"));
        Assert.False(PromotionTypes.IsValid(null));
        Assert.Equal(["WITH_VAT_RECOURSE", "WITHOUT_VAT_RECOURSE"], PromotionVatTreatments.All);
        Assert.Equal(["sales_quote", "sales_order", "cpq_quote"], MarginDocumentTypes.All);
        Assert.True(MarginDocumentTypes.IsValid("sales_quote"));
        Assert.False(MarginDocumentTypes.IsValid("quote"));
        Assert.False(MarginDocumentTypes.IsValid(null));
    }
}

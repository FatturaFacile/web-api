// <copyright file="SwissVatInputTaxAdjustmentTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.SwissVat;

namespace FatturaFacile.UnitTests.Domain.SwissVat;

public sealed class SwissVatInputTaxAdjustmentTests
{
    private static readonly InputTaxAdjustmentValues Valid = new("autoconsumo", new DateOnly(2026, 3, 1), "movable", " Laptop ", " R-1 ", 1000m, 8.1m, 2, 50m, 12.345m, " note ");

    [Fact]
    public void Constructor_DerivesTheBoxTheLegalBasisAndTheFiscalYear()
    {
        var adjustment = new SwissVatInputTaxAdjustment(Valid);

        Assert.Equal(("autoconsumo", "415", "Art. 31 MWSTG", 2026, "draft", true), (adjustment.AdjustmentType, adjustment.AfcBox, adjustment.LegalBasis, adjustment.FiscalYear, adjustment.Status, adjustment.IsDraft));
        Assert.Equal(("Laptop", "R-1", "note", 12.35m), (adjustment.Description, adjustment.ReferenceDocument, adjustment.Notes, adjustment.AdjustmentAmountChf));
        Assert.Null(adjustment.SwissVatReturnId);
        Assert.Null(adjustment.ApprovedBy);
        Assert.Null(adjustment.TenantId);
    }

    [Fact]
    public void ToValues_RoundTripsTheFields()
    {
        var adjustment = new SwissVatInputTaxAdjustment(Valid);

        var values = adjustment.ToValues();

        Assert.Equal(("Laptop", 12.35m, "movable"), (values.Description, values.AdjustmentAmountChf, values.AssetCategory));
    }

    [Fact]
    public void Revise_ReplacesTheFieldsOfADraftAndRederivesTheBox()
    {
        var adjustment = new SwissVatInputTaxAdjustment(Valid);

        adjustment.Revise(Valid with { AdjustmentType = "subsidy_reduction", EffectiveDate = new DateOnly(2027, 1, 1), AdjustmentAmountChf = 5m, Description = "Subsidy" });

        Assert.Equal(("subsidy_reduction", "420", "Art. 33 MWSTG", 2027, "Subsidy", 5m), (adjustment.AdjustmentType, adjustment.AfcBox, adjustment.LegalBasis, adjustment.FiscalYear, adjustment.Description, adjustment.AdjustmentAmountChf));
    }

    [Fact]
    public void Approve_FreezesTheAdjustmentAndRecordsTheUser()
    {
        var user = Guid.NewGuid();
        var adjustment = new SwissVatInputTaxAdjustment(Valid);

        adjustment.Approve(user);

        Assert.Equal(("approved", user, false), (adjustment.Status, adjustment.ApprovedBy, adjustment.IsDraft));
        _ = Assert.Throws<InvalidOperationException>(() => adjustment.Revise(Valid));
        _ = Assert.Throws<InvalidOperationException>(() => adjustment.Approve(user));
    }

    [Fact]
    public void AssignTenant_StoresTheTenant()
    {
        var tenant = Guid.NewGuid();
        var adjustment = new SwissVatInputTaxAdjustment(Valid);

        adjustment.AssignTenant(tenant);

        Assert.Equal(tenant, adjustment.TenantId);
    }

    [Theory]
    [InlineData("type")]
    [InlineData("category")]
    [InlineData("vatRateLow")]
    [InlineData("vatRateHigh")]
    [InlineData("ratioLow")]
    [InlineData("ratioHigh")]
    [InlineData("yearsLow")]
    [InlineData("yearsHigh")]
    [InlineData("amount")]
    [InlineData("cost")]
    public void Constructor_RejectsInvalidValues(string which)
    {
        var values = which switch
        {
            "type" => Valid with { AdjustmentType = "x" },
            "category" => Valid with { AssetCategory = "x" },
            "vatRateLow" => Valid with { OriginalVatRate = -1m },
            "vatRateHigh" => Valid with { OriginalVatRate = 101m },
            "ratioLow" => Valid with { PrivateOrExemptRatio = -1m },
            "ratioHigh" => Valid with { PrivateOrExemptRatio = 101m },
            "yearsLow" => Valid with { YearsElapsed = -1 },
            "yearsHigh" => Valid with { YearsElapsed = 31 },
            "amount" => Valid with { AdjustmentAmountChf = -1m },
            _ => Valid with { OriginalCostChf = -1m },
        };

        _ = Assert.Throws<ArgumentException>(() => new SwissVatInputTaxAdjustment(values));
    }

    [Fact]
    public void Constructor_AcceptsTheBoundaryValuesAndEmptyOptionals()
    {
        var adjustment = new SwissVatInputTaxAdjustment(Valid with { OriginalVatRate = 100m, PrivateOrExemptRatio = 0m, YearsElapsed = 30, AssetCategory = null, ReferenceDocument = null, Notes = " ", OriginalCostChf = null, AdjustmentAmountChf = 0m });

        Assert.Equal((null, null, null), (adjustment.AssetCategory, adjustment.ReferenceDocument, adjustment.Notes));
    }

    [Fact]
    public void Constructor_RejectsABlankDescriptionAndNull()
    {
        _ = Assert.Throws<ArgumentException>(() => new SwissVatInputTaxAdjustment(Valid with { Description = " " }));
        _ = Assert.Throws<ArgumentNullException>(() => new SwissVatInputTaxAdjustment(null!));
    }
}

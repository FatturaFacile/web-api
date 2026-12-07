// <copyright file="SaveInputTaxAdjustmentCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.SwissVat.Adjustments;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.SwissVat.Adjustments;

public sealed class SaveInputTaxAdjustmentCommandValidatorTests
{
    private readonly SaveInputTaxAdjustmentCommandValidator _validator = new();

    [Fact]
    public async Task Validate_AcceptsACompleteCreation()
    {
        var result = await _validator.ValidateAsync(Valid());

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_RequiresTheFieldsOfACreation()
    {
        var result = await _validator.ValidateAsync(new SaveInputTaxAdjustmentCommand());

        Assert.Equal(["adjustment_type", "description", "effective_date"], Names(result));
    }

    [Fact]
    public async Task Validate_RejectsBadValues()
    {
        var result = await _validator.ValidateAsync(Valid() with
        {
            AdjustmentType = Some<string?>("x"),
            AssetCategory = Some<string?>("x"),
            Description = Some<string?>(new string('d', 256)),
            ReferenceDocument = Some<string?>(new string('r', 101)),
            Notes = Some<string?>(new string('n', 2001)),
            OriginalCostChf = Some<decimal?>(0m),
            AdjustmentAmountChf = Some<decimal?>(0m),
            OriginalVatRate = Some<decimal?>(101m),
            PrivateOrExemptRatio = Some<decimal?>(-1m),
            YearsElapsed = Some<int?>(31),
        });

        Assert.Equal(["adjustment_amount_chf", "adjustment_type", "asset_category", "description", "notes", "original_cost_chf", "original_vat_rate", "private_or_exempt_ratio", "reference_document", "years_elapsed"], Names(result));
    }

    [Fact]
    public async Task Validate_RejectsTheOtherSideOfEachRange()
    {
        var result = await _validator.ValidateAsync(Valid() with
        {
            OriginalVatRate = Some<decimal?>(-1m),
            PrivateOrExemptRatio = Some<decimal?>(101m),
            YearsElapsed = Some<int?>(-1),
        });

        Assert.Equal(["original_vat_rate", "private_or_exempt_ratio", "years_elapsed"], Names(result));
    }

    [Fact]
    public async Task Validate_AcceptsTheBoundaryValuesAndNulls()
    {
        var edges = await _validator.ValidateAsync(Valid() with
        {
            Description = Some<string?>(new string('d', 255)),
            OriginalVatRate = Some<decimal?>(0m),
            PrivateOrExemptRatio = Some<decimal?>(100m),
            YearsElapsed = Some<int?>(0),
            AssetCategory = Some<string?>("service"),
        });
        var nulls = await _validator.ValidateAsync(Valid() with
        {
            AssetCategory = Some<string?>(null),
            OriginalCostChf = Some<decimal?>(null),
            AdjustmentAmountChf = Some<decimal?>(null),
            OriginalVatRate = Some<decimal?>(null),
            PrivateOrExemptRatio = Some<decimal?>(null),
            YearsElapsed = Some<int?>(null),
        });

        Assert.True(edges.IsValid);
        Assert.True(nulls.IsValid);
    }

    [Fact]
    public async Task Validate_AcceptsAnUpdateWithoutFields()
    {
        var result = await _validator.ValidateAsync(new SaveInputTaxAdjustmentCommand(Guid.NewGuid()));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_UpdateRejectsNullsOfTheRequiredFields()
    {
        var result = await _validator.ValidateAsync(new SaveInputTaxAdjustmentCommand(Guid.NewGuid())
        {
            AdjustmentType = Some<string?>(null),
            EffectiveDate = Some<DateOnly?>(null),
            Description = Some<string?>(null),
        });

        Assert.Equal(["adjustment_type", "description", "effective_date"], Names(result));
    }

    private static Optional<T> Some<T>(T value) => new(value);

    private static SaveInputTaxAdjustmentCommand Valid() => new()
    {
        AdjustmentType = Some<string?>("autoconsumo"),
        EffectiveDate = Some<DateOnly?>(new DateOnly(2026, 3, 1)),
        Description = Some<string?>("Laptop"),
    };

    private static IEnumerable<string> Names(ValidationResult result) =>
        result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal);
}

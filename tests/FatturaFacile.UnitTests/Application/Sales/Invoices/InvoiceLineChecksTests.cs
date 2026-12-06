// <copyright file="InvoiceLineChecksTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Sales;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Sales.Invoices;

public sealed class InvoiceLineChecksTests
{
    private readonly Mock<IProductLookup> _products = new();

    public InvoiceLineChecksTests()
    {
        _products.Setup(p => p.ExistsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
    }

    [Fact]
    public async Task ValidLines_ProduceNoFailure()
    {
        var full = Valid() with
        {
            ProductId = Guid.NewGuid(),
            DiscountPercentage = 100m,
            TaricCode = "12345678",
            CountryOfOrigin = "CH",
            OriginType = InvoiceItem.OriginPreferential,
            MadeInLabel = "Swiss made",
            CompetenceStartDate = new DateOnly(2026, 1, 1),
            CompetenceEndDate = new DateOnly(2026, 1, 1),
        };

        var result = await Check([Valid(), full, Valid() with { TaricCode = "123456", OriginType = InvoiceItem.OriginNonPreferential, TaxRate = 100m, UnitPrice = 0m }, Valid() with { TaricCode = "1234567890" }]);

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task UnknownProduct_IsReportedOnItsLine()
    {
        var missing = Guid.NewGuid();
        _products.Setup(p => p.ExistsAsync(missing, It.IsAny<CancellationToken>())).ReturnsAsync(false);

        var result = await Check([Valid(), Valid() with { ProductId = missing }]);

        var error = Assert.Single(result.Errors);
        Assert.Equal("items.1.product_id", error.PropertyName);
        Assert.Equal("The selected items.1.product_id is invalid.", error.ErrorMessage);
    }

    [Fact]
    public async Task Description_IsRequiredAndBounded()
    {
        var result = await Check(
        [
            Valid() with { Description = " " },
            Valid() with { Description = new string('d', InvoiceItem.DescriptionMaxLength + 1) },
        ]);

        Assert.Equal(["items.0.description", "items.1.description"], result.Errors.Select(e => e.PropertyName));
        Assert.Equal("The items.0.description field is required.", result.Errors[0].ErrorMessage);
        Assert.Equal("The items.1.description field must not be greater than 1000 characters.", result.Errors[1].ErrorMessage);
    }

    [Fact]
    public async Task Numbers_AreRequiredAndRanged()
    {
        var result = await Check(
        [
            Valid() with { Quantity = null, UnitPrice = null, TaxRate = null },
            Valid() with { Quantity = 0m, UnitPrice = -1m, TaxRate = -1m, DiscountPercentage = -1m },
            Valid() with { TaxRate = 100.5m, DiscountPercentage = 101m },
        ]);

        Assert.Equal(
            [
                "The items.0.quantity field is required.",
                "The items.0.unit_price field is required.",
                "The items.0.tax_rate field is required.",
                "The items.1.quantity field must be greater than 0.",
                "The items.1.unit_price field must be at least 0.",
                "The items.1.tax_rate field must be at least 0.",
                "The items.1.discount_percentage field must be at least 0.",
                "The items.2.tax_rate field must not be greater than 100.",
                "The items.2.discount_percentage field must not be greater than 100.",
            ],
            result.Errors.Select(e => e.ErrorMessage));
    }

    [Fact]
    public async Task Customs_AreChecked()
    {
        var result = await Check(
        [
            Valid() with
            {
                TaricCode = "12AB",
                CountryOfOrigin = "CHE",
                OriginType = "other",
                MadeInLabel = new string('m', InvoiceItem.MadeInLabelMaxLength + 1),
            },
        ]);

        Assert.Equal(
            ["items.0.taric_code", "items.0.country_of_origin", "items.0.origin_type", "items.0.made_in_label"],
            result.Errors.Select(e => e.PropertyName));
    }

    [Fact]
    public async Task CompetencePeriod_NeedsBothDatesInOrder()
    {
        var day = new DateOnly(2026, 5, 10);

        var result = await Check(
        [
            Valid() with { CompetenceStartDate = day },
            Valid() with { CompetenceEndDate = day },
            Valid() with { CompetenceStartDate = day, CompetenceEndDate = day.AddDays(-1) },
        ]);

        Assert.Equal(
            ["items.0.competence_end_date", "items.1.competence_start_date", "items.2.competence_end_date"],
            result.Errors.Select(e => e.PropertyName));
    }

    [Fact]
    public async Task NullArguments_Throw()
    {
        var context = new ValidationContext<object>(new object());

        await Assert.ThrowsAsync<ArgumentNullException>(() => InvoiceLineChecks.ValidateAsync(null!, context, _products.Object, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => InvoiceLineChecks.ValidateAsync<object>([], null!, _products.Object, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => InvoiceLineChecks.ValidateAsync([], context, null!, CancellationToken.None));
    }

    private static InvoiceLineInput Valid() => new(null, "Item", 1m, 10m, 22m, null);

    private async Task<ValidationResult> Check(IReadOnlyList<InvoiceLineInput> items)
    {
        var validator = new InlineValidator<IReadOnlyList<InvoiceLineInput>>();
        validator.RuleFor(x => x).CustomAsync((list, context, cancellationToken) =>
            InvoiceLineChecks.ValidateAsync(list, context, _products.Object, cancellationToken));
        return await validator.ValidateAsync(items);
    }
}

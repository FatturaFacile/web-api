// <copyright file="SaveBlanketAgreementCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.BlanketAgreements;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Sales.BlanketAgreements;

public sealed class SaveBlanketAgreementCommandValidatorTests
{
    private readonly InMemoryRepository<Contact> _contacts = new();
    private readonly Mock<IProductLookup> _products = new();
    private readonly Guid _unknownProduct = Guid.NewGuid();
    private readonly Contact _contact = new(ContactTypes.Customer, "CH");

    public SaveBlanketAgreementCommandValidatorTests()
    {
        _contacts.Items.Add(_contact);
        _products.Setup(p => p.ExistsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _products.Setup(p => p.ExistsAsync(_unknownProduct, It.IsAny<CancellationToken>())).ReturnsAsync(false);
    }

    [Fact]
    public async Task Save_WithTheRequiredFields_IsValid() =>
        Assert.True((await Validate(Valid())).IsValid);

    [Fact]
    public async Task Save_WithEveryOptionalFieldAtItsBound_IsValid()
    {
        var command = Valid() with
        {
            CurrencyCode = Set<string?>("CHF"),
            ExchangeRate = Set<decimal?>(0.0001m),
            PricingLockMode = Set<string?>(BlanketPricingLockModes.SpotPriceWithDiscount),
            OverReleaseTolerancePercent = Set<decimal?>(100m),
            TotalCommittedAmount = Set<decimal?>(0m),
            PaymentTerms = Set<string?>(new string('p', BlanketAgreement.PaymentTermsMaxLength)),
            Incoterms = Set<string?>(new string('i', BlanketAgreement.IncotermsMaxLength)),
            Lines = Set<IReadOnlyList<BlanketAgreementLineInput>?>([Line(product: Guid.NewGuid(), quantity: 0m, price: 0m, discount: 100m, tax: 100m, amount: 0m)]),
        };

        Assert.True((await Validate(command)).IsValid);
    }

    [Fact]
    public async Task Save_WithoutFields_ReportsTheRequiredOnes() =>
        Assert.Equal(
            ["agreement_type", "contact_id", "lines", "valid_from", "valid_to"],
            Fields(await Validate(new SaveBlanketAgreementCommand())));

    [Fact]
    public async Task Update_WithoutFields_IsValid() =>
        Assert.True((await Validate(new SaveBlanketAgreementCommand(Guid.NewGuid()))).IsValid);

    [Fact]
    public async Task Update_SendingNullForTheRequiredFields_ReportsThem()
    {
        var command = new SaveBlanketAgreementCommand(Guid.NewGuid())
        {
            ContactId = Set<Guid?>(null),
            AgreementType = Set<string?>(null),
            ValidFrom = Set<DateOnly?>(null),
            ValidTo = Set<DateOnly?>(null),
            Lines = Set<IReadOnlyList<BlanketAgreementLineInput>?>(null),
        };

        Assert.Equal(["agreement_type", "contact_id", "lines", "valid_from", "valid_to"], Fields(await Validate(command)));
    }

    [Fact]
    public async Task Save_RefusesAnUnknownContact()
    {
        var result = await Validate(Valid() with { ContactId = Set<Guid?>(Guid.NewGuid()) });

        Assert.Equal(["contact_id"], Fields(result));
        Assert.Equal("The selected contact id is invalid.", Assert.Single(result.Errors).ErrorMessage);
    }

    [Fact]
    public async Task Save_RefusesAnUnknownAgreementType()
    {
        Assert.Contains("agreement_type", Fields(await Validate(Valid() with { AgreementType = Set<string?>("bogus") })));
        Assert.True((await Validate(Valid() with { AgreementType = Set<string?>("value_based") })).IsValid);
    }

    [Fact]
    public async Task Save_ChecksThePeriod()
    {
        Assert.Contains("valid_to", Fields(await Validate(Valid() with { ValidTo = Set<DateOnly?>(new DateOnly(2025, 12, 31)) })));
        Assert.True((await Validate(Valid() with { ValidTo = Set<DateOnly?>(new DateOnly(2026, 1, 1)) })).IsValid);
        Assert.DoesNotContain("valid_to", Fields(await Validate(Valid() with { ValidFrom = Set<DateOnly?>(null), ValidTo = Set<DateOnly?>(new DateOnly(2025, 12, 31)) })));
        Assert.DoesNotContain("valid_to", Fields(await Validate(new SaveBlanketAgreementCommand(Guid.NewGuid()) { ValidTo = Set<DateOnly?>(new DateOnly(2025, 12, 31)) })));
    }

    [Theory]
    [InlineData("EU")]
    [InlineData("EURO")]
    [InlineData("")]
    public async Task Save_RefusesACurrencyThatIsNotThreeCharactersLong(string currency)
    {
        var result = await Validate(Valid() with { CurrencyCode = Set<string?>(currency) });

        Assert.Equal(["currency_code"], Fields(result));
        Assert.Equal("The currency code field must be 3 characters.", Assert.Single(result.Errors).ErrorMessage);
    }

    [Fact]
    public async Task Save_AcceptsANullCurrency() =>
        Assert.True((await Validate(Valid() with { CurrencyCode = Set<string?>(null) })).IsValid);

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task Save_RefusesANonPositiveExchangeRate(int rate) =>
        Assert.Equal(["exchange_rate"], Fields(await Validate(Valid() with { ExchangeRate = Set<decimal?>(rate) })));

    [Fact]
    public async Task Save_AcceptsANullExchangeRate() =>
        Assert.True((await Validate(Valid() with { ExchangeRate = Set<decimal?>(null) })).IsValid);

    [Fact]
    public async Task Save_RefusesAnUnknownPricingLockMode()
    {
        Assert.Equal(["pricing_lock_mode"], Fields(await Validate(Valid() with { PricingLockMode = Set<string?>("bogus") })));
        Assert.True((await Validate(Valid() with { PricingLockMode = Set<string?>("fixed_contract_price") })).IsValid);
        Assert.True((await Validate(Valid() with { PricingLockMode = Set<string?>(null) })).IsValid);
    }

    [Fact]
    public async Task Save_ChecksTheTolerance()
    {
        var negative = await Validate(Valid() with { OverReleaseTolerancePercent = Set<decimal?>(-0.01m) });
        var above = await Validate(Valid() with { OverReleaseTolerancePercent = Set<decimal?>(100.01m) });

        Assert.Equal("The over release tolerance percent field must be at least 0.", Assert.Single(negative.Errors).ErrorMessage);
        Assert.Equal("The over release tolerance percent field must not be greater than 100.", Assert.Single(above.Errors).ErrorMessage);
        Assert.True((await Validate(Valid() with { OverReleaseTolerancePercent = Set<decimal?>(0m) })).IsValid);
        Assert.True((await Validate(Valid() with { OverReleaseTolerancePercent = Set<decimal?>(null) })).IsValid);
    }

    [Fact]
    public async Task Save_ChecksTheCommittedAmountTheTermsAndTheIncoterms()
    {
        Assert.Equal(["total_committed_amount"], Fields(await Validate(Valid() with { TotalCommittedAmount = Set<decimal?>(-1m) })));
        Assert.Equal(["payment_terms"], Fields(await Validate(Valid() with { PaymentTerms = Set<string?>(new string('p', BlanketAgreement.PaymentTermsMaxLength + 1)) })));
        Assert.Equal(["incoterms"], Fields(await Validate(Valid() with { Incoterms = Set<string?>(new string('i', BlanketAgreement.IncotermsMaxLength + 1)) })));
    }

    [Fact]
    public async Task Save_RefusesAnEmptyListOfLines()
    {
        var result = await Validate(Valid() with { Lines = Set<IReadOnlyList<BlanketAgreementLineInput>?>([]) });

        Assert.Equal(["lines"], Fields(result));
        Assert.Equal("The lines field must have at least 1 items.", Assert.Single(result.Errors).ErrorMessage);
    }

    [Fact]
    public async Task Save_ReportsAMissingListOfLines()
    {
        var result = await Validate(Valid() with { Lines = default });

        Assert.Equal("The lines field is required.", Assert.Single(result.Errors).ErrorMessage);
    }

    [Fact]
    public async Task Save_ChecksTheProductAndTheTextsOfTheLines()
    {
        var result = await Validate(Valid() with
        {
            Lines = Set<IReadOnlyList<BlanketAgreementLineInput>?>(
            [
                Line(product: _unknownProduct),
                Line(description: " ", unit: new string('u', BlanketAgreementLine.UomMaxLength + 1)),
                Line(description: new string('d', BlanketAgreementLine.DescriptionMaxLength + 1)),
            ]),
        });

        Assert.Equal(["lines.0.product_id", "lines.1.description", "lines.1.unit_of_measure", "lines.2.description"], Fields(result));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The selected lines.0.product id is invalid.", StringComparison.Ordinal));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The lines.1.description field is required when lines is present.", StringComparison.Ordinal));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The lines.2.description field must not be greater than 255 characters.", StringComparison.Ordinal));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The lines.1.unit of measure field must not be greater than 20 characters.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Save_RefusesNegativeLineNumbers()
    {
        var result = await Validate(Valid() with
        {
            Lines = Set<IReadOnlyList<BlanketAgreementLineInput>?>([Line(quantity: -1m, price: -1m, discount: -1m, tax: -1m, amount: -1m)]),
        });

        Assert.Equal(["lines.0.discount_percent", "lines.0.target_amount", "lines.0.target_quantity", "lines.0.tax_rate", "lines.0.unit_price"], Fields(result));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The lines.0.unit price field must be at least 0.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Save_RefusesPercentagesAboveOneHundred()
    {
        var result = await Validate(Valid() with
        {
            Lines = Set<IReadOnlyList<BlanketAgreementLineInput>?>([Line(discount: 100.01m, tax: 101m)]),
        });

        Assert.Equal(["lines.0.discount_percent", "lines.0.tax_rate"], Fields(result));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The lines.0.tax rate field must not be greater than 100.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Save_RequiresThePriceAndTheTaxRateOfEachLine()
    {
        var result = await Validate(Valid() with
        {
            Lines = Set<IReadOnlyList<BlanketAgreementLineInput>?>(
            [
                Line(),
                new BlanketAgreementLineInput(null, "Widget", null, null, null, null, null, null, null),
            ]),
        });

        Assert.Equal(["lines.1.tax_rate", "lines.1.unit_price"], Fields(result));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The lines.1.unit price field is required when lines is present.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task ChecksOfTheLines_NullArguments_Throw()
    {
        var context = new ValidationContext<object>(new object());

        await Assert.ThrowsAsync<ArgumentNullException>(() => BlanketAgreementLineChecks.ValidateAsync(null!, context, _products.Object, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => BlanketAgreementLineChecks.ValidateAsync<object>([], null!, _products.Object, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => BlanketAgreementLineChecks.ValidateAsync([], context, null!, CancellationToken.None));
    }

    private static Optional<T> Set<T>(T value) => new(value);

    private static List<string> Fields(ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A test builder mirrors the fields of the line.")]
    private static BlanketAgreementLineInput Line(
        Guid? product = null,
        string? description = "Widget",
        string? unit = "KG",
        decimal? quantity = 10m,
        decimal? price = 5m,
        decimal? discount = 0m,
        decimal? tax = 22m,
        decimal? amount = null) =>
        new(product, description, unit, quantity, price, discount, tax, amount, null);

    private SaveBlanketAgreementCommand Valid() => new()
    {
        ContactId = Set<Guid?>(_contact.Id),
        AgreementType = Set<string?>("quantity_based"),
        ValidFrom = Set<DateOnly?>(new DateOnly(2026, 1, 1)),
        ValidTo = Set<DateOnly?>(new DateOnly(2026, 12, 31)),
        Lines = Set<IReadOnlyList<BlanketAgreementLineInput>?>([Line()]),
    };

    private Task<ValidationResult> Validate(SaveBlanketAgreementCommand command) =>
        new SaveBlanketAgreementCommandValidator(_contacts, _products.Object).ValidateAsync(command);
}

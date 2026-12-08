// <copyright file="CreateBezugsteuerEntryCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissVat.Bezugsteuer;

namespace FatturaFacile.UnitTests.Application.SwissVat.Bezugsteuer;

public sealed class CreateBezugsteuerEntryCommandValidatorTests
{
    private readonly CreateBezugsteuerEntryCommandValidator _validator = new();

    [Fact]
    public void AValidCommand_Passes() => Assert.True(_validator.Validate(Command()).IsValid);

    [Fact]
    public void AnEmptyCommand_ListsTheRequiredFields()
    {
        var result = _validator.Validate(new CreateBezugsteuerEntryCommand());

        Assert.Equal(
            ["description", "invoice_date", "original_net_amount", "supplier_country", "supplier_name"],
            result.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
    }

    [Fact]
    public void InvalidValues_AreReportedPerField()
    {
        var result = _validator.Validate(Command() with
        {
            SupplierName = new string('n', 191),
            SupplierCountry = "DEU",
            SupplierVatNumber = new string('v', 51),
            InvoiceNumber = new string('i', 81),
            ServiceCategory = "x",
            Description = new string('d', 256),
            Currency = "EU",
            OriginalNetAmount = 0m,
            ExchangeRate = 0m,
            VatRatePercent = 101m,
        });

        Assert.Equal(
            ["currency", "description", "exchange_rate", "invoice_number", "original_net_amount", "service_category", "supplier_country", "supplier_name", "supplier_vat_number", "vat_rate_percent"],
            result.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
    }

    [Theory]
    [InlineData("CH")]
    [InlineData("li")]
    public void ADomesticSupplier_IsRefused(string country) =>
        Assert.Equal(["supplier_country"], _validator.Validate(Command() with { SupplierCountry = country }).Errors.Select(e => e.PropertyName));

    [Fact]
    public void ANegativeRate_IsRefused() =>
        Assert.Equal(["vat_rate_percent"], _validator.Validate(Command() with { VatRatePercent = -1m }).Errors.Select(e => e.PropertyName));

    private static CreateBezugsteuerEntryCommand Command() => new()
    {
        SupplierName = "ACME",
        SupplierCountry = "DE",
        InvoiceDate = new DateOnly(2026, 2, 1),
        Description = "Hosting",
        OriginalNetAmount = 10m,
        Currency = "EUR",
        ExchangeRate = 0.9m,
        VatRatePercent = 8.1m,
        ServiceCategory = "software_cloud",
    };
}

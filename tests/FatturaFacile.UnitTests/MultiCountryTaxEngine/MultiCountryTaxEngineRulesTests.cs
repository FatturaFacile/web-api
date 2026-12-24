// <copyright file="MultiCountryTaxEngineRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.MultiCountryTaxEngine;

namespace FatturaFacile.UnitTests.MultiCountryTaxEngine;

/// <summary>Tests of the number formats, the UBL document and the request rules.</summary>
public sealed class MultiCountryTaxEngineRulesTests
{
    /// <summary>Numbers are normalised and checked against the format of their country.</summary>
    /// <param name="country">The country.</param>
    /// <param name="number">The number.</param>
    /// <param name="valid">The expected outcome.</param>
    [Theory]
    [InlineData("IT", "it 12345678901", true)]
    [InlineData("IT", "123", false)]
    [InlineData("CH", "CHE-123.456.789 TVA", true)]
    [InlineData("DE", "DE123456789", true)]
    [InlineData("FR", "FRXX123456789", true)]
    [InlineData("AT", "ATU12345678", true)]
    [InlineData("ES", "ESX1234567X", true)]
    [InlineData("NL", "NL123456789B01", true)]
    [InlineData("PL", "PL12345678", true)]
    [InlineData("PL", "1234", false)]
    public void Matches_NormalisedNumber_FollowsCountryFormat(string country, string number, bool valid) =>
        Assert.Equal(valid, VatNumberFormat.Matches(country, VatNumberFormat.Normalize(number)));

    /// <summary>An exemption reason appears only outside the standard category, and the digest is stable.</summary>
    [Fact]
    public void Build_ExemptResolution_WritesExemption()
    {
        var resolution = new TaxResolutionDto
        {
            Uncl5305CategoryCode = "E",
            VatexCode = "VATEX-EU-O",
            LegalReference = "Art. 10",
            NetAmount = 10m,
            GrossAmount = 10m,
            SupplyDate = new DateOnly(2026, 6, 15),
        };

        var document = PeppolInvoiceXml.Build("A-1", new DateOnly(2026, 6, 16), "EUR", resolution);
        resolution.Uncl5305CategoryCode = "S";
        var standard = PeppolInvoiceXml.Build("A-1", new DateOnly(2026, 6, 16), "EUR", resolution);

        Assert.Contains("<cbc:TaxExemptionReason>Art. 10</cbc:TaxExemptionReason>", document.Xml, StringComparison.Ordinal);
        Assert.DoesNotContain("<cbc:TaxExemptionReason>", standard.Xml, StringComparison.Ordinal);
        Assert.Contains("<cbc:PayableAmount currencyID=\"EUR\">10.00</cbc:PayableAmount>", document.Xml, StringComparison.Ordinal);
        Assert.Equal(64, document.Sha256Hash.Length);
    }

    /// <summary>The optional invoice facts have defaults.</summary>
    [Fact]
    public void Defaults_EmptyFacts_AreFilled()
    {
        var empty = new ResolveTaxCommand();
        var full = new ResolveTaxCommand { InvoiceNumber = "A-2", CurrencyCode = "chf" };
        var now = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        Assert.Equal("EUR", TaxSupplyDefaults.Currency(empty));
        Assert.Equal("CHF", TaxSupplyDefaults.Currency(full));
        Assert.StartsWith("INV-", TaxSupplyDefaults.InvoiceNumber(empty, now), StringComparison.Ordinal);
        Assert.Equal("A-2", TaxSupplyDefaults.InvoiceNumber(full, now));
    }

    /// <summary>The requests refuse missing and unknown values.</summary>
    [Fact]
    public void Validators_InvalidRequests_AreRefused()
    {
        var supply = new ResolveTaxCommandValidator().Validate(new ResolveTaxCommand { BuyerType = "B2X", InvoiceNumber = "a\u0001" });
        var rule = new CreateTaxMatrixRuleCommandValidator().Validate(new CreateTaxMatrixRuleCommand { BuyerType = "ANY", Priority = 0 });
        var number = new ValidateVatCommandValidator().Validate(new ValidateVatCommand("ITA", VatNumber: null));

        Assert.Contains(supply.Errors, e => string.Equals(e.PropertyName, "BuyerType", StringComparison.Ordinal));
        Assert.Contains(supply.Errors, e => string.Equals(e.PropertyName, "InvoiceNumber", StringComparison.Ordinal));
        Assert.DoesNotContain(rule.Errors, e => string.Equals(e.PropertyName, "BuyerType", StringComparison.Ordinal));
        Assert.Contains(rule.Errors, e => string.Equals(e.PropertyName, "Priority", StringComparison.Ordinal));
        Assert.Equal(2, number.Errors.Count);
    }
}

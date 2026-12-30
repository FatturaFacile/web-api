// <copyright file="TaxEngineAdministrationValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.TaxEngine;

namespace FatturaFacile.UnitTests.TaxEngine;

/// <summary>Tests of the validators of the settings, ledger, pro rata and rate requests.</summary>
public sealed class TaxEngineAdministrationValidatorTests
{
    /// <summary>Absent settings are valid; explicit invalid values are not.</summary>
    [Fact]
    public void Settings_RefuseInvalidValuesOnly()
    {
        var validator = new SaveTaxSettingsCommandValidator();

        var empty = validator.Validate(new SaveTaxSettingsCommand());
        var invalid = validator.Validate(new SaveTaxSettingsCommand
        {
            FiscalCountry = new Optional<string?>("FR"),
            ViesActive = new Optional<bool?>(value: null),
            OssVoluntaryOptIn = new Optional<bool?>(value: null),
            IossRegistered = new Optional<bool?>(value: null),
            ChMailOrderOptIn = new Optional<bool?>(value: null),
            VatIdentificationNumber = new Optional<string?>(new string('1', 31)),
            IossNumber = new Optional<string?>(new string('1', 21)),
        });

        Assert.True(empty.IsValid);
        Assert.Equal(7, invalid.Errors.Count);
    }

    /// <summary>The errors of the line keep the names of its fields.</summary>
    [Fact]
    public void Record_ReportsTheLineAndDocumentFields()
    {
        var result = new RecordTaxTransactionCommandValidator().Validate(new RecordTaxTransactionCommand { DocumentType = "quote" });

        Assert.Contains(result.Errors, e => e.PropertyName.EndsWith("SellerCountry", StringComparison.OrdinalIgnoreCase) || string.Equals(e.PropertyName, "seller_country", StringComparison.Ordinal));
        Assert.True(result.Errors.Count > 3);
    }

    /// <summary>The pro rata preview needs an ordered, bounded period.</summary>
    [Fact]
    public void ProRata_RefusesAReversedOrEndlessPeriod()
    {
        var validator = new PreviewProRataSplitQueryValidator();
        var query = new PreviewProRataSplitQuery { VatCode = "CH-STD", NetAmount = 1, Currency = "CHF", ServicePeriodStartDate = new DateOnly(2024, 1, 1), ServicePeriodEndDate = new DateOnly(2024, 1, 1) };

        Assert.True(validator.Validate(query).IsValid);
        Assert.False(validator.Validate(query with { ServicePeriodEndDate = new DateOnly(2023, 1, 1) }).IsValid);
        Assert.False(validator.Validate(query with { ServicePeriodEndDate = new DateOnly(2200, 1, 1) }).IsValid);
        Assert.False(validator.Validate(query with { AllocationMethod = "nope" }).IsValid);
        Assert.False(validator.Validate(new PreviewProRataSplitQuery()).IsValid);
    }

    /// <summary>The rate filter and the interval refuse malformed values.</summary>
    [Fact]
    public void Rates_RefuseMalformedValues()
    {
        var filter = new ListTaxVatRatesQueryValidator();
        var interval = new SaveTaxVatRateIntervalCommandValidator();

        Assert.True(filter.Validate(new ListTaxVatRatesQuery(Country: null, Category: null, OnDate: null, Search: null)).IsValid);
        Assert.Equal(4, filter.Validate(new ListTaxVatRatesQuery("ABCDEF", "nope", "1.1.2024", new string('x', 81))).Errors.Count);
        Assert.False(interval.Validate(new SaveTaxVatRateIntervalCommand()).IsValid);
        Assert.True(interval.Validate(new SaveTaxVatRateIntervalCommand { ValidFromDate = new DateOnly(2027, 1, 1), PercentageRate = 8.1m, EstvFormCodeCh = "303", SdiNaturaCodeIt = "N7" }).IsValid);
    }
}

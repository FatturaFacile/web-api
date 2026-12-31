// <copyright file="SdsRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DangerousGoods;
using FatturaFacile.Domain.Crm;

namespace FatturaFacile.UnitTests.Application.DangerousGoods;

/// <summary>The language of the safety data sheets and the rules of the ledger and catalogue filters.</summary>
public sealed class SdsRulesTests
{
    /// <summary>The preferred language wins, then the country, then English.</summary>
    /// <param name="preferred">The document language of the customer.</param>
    /// <param name="country">The country of the customer.</param>
    /// <param name="expected">The language of the sheet.</param>
    [Theory]
    [InlineData("fr", "IT", "fr")]
    [InlineData(null, "IT", "it")]
    [InlineData(null, "LI", "de")]
    [InlineData(null, "MC", "fr")]
    [InlineData(null, "US", "en")]
    public void CustomerLanguage_FollowsPreferenceThenCountry(string? preferred, string country, string expected)
    {
        var customer = new Contact(ContactTypes.Customer, country);
        customer.SetDocumentLanguage(preferred);

        Assert.Equal(expected, SdsDispatcher.CustomerLanguage(customer));
    }

    /// <summary>Unknown values, inverted periods and oversized pages of the ledger are refused.</summary>
    [Fact]
    public void LedgerFilters_AreValidated()
    {
        var validator = new ListSdsDeliveriesQueryValidator();
        var wrong = new SdsLedgerFilter(CustomerId: null, ProductId: null, "lost", "whim", new DateOnly(2026, 2, 1), new DateOnly(2026, 1, 1));
        var empty = new SdsLedgerFilter(CustomerId: null, ProductId: null, Status: null, Trigger: null, From: null, To: null);

        var refused = validator.Validate(new ListSdsDeliveriesQuery(wrong, 0, 101));
        var accepted = validator.Validate(new ListSdsDeliveriesQuery(empty, Page: null, PerPage: null));

        Assert.Equal(["page", "per_page", "status", "to", "trigger"], refused.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
        Assert.True(accepted.IsValid);
    }

    /// <summary>The export accepts only CSV and PDF.</summary>
    /// <param name="format">The format.</param>
    /// <param name="valid">Whether it is accepted.</param>
    [Theory]
    [InlineData("csv", true)]
    [InlineData("pdf", true)]
    [InlineData("xml", false)]
    public void Export_AcceptsCsvAndPdf(string format, bool valid)
    {
        var filter = new SdsLedgerFilter(CustomerId: null, ProductId: null, Status: null, Trigger: null, From: null, To: null);

        Assert.Equal(valid, new ExportSdsDeliveriesQueryValidator().Validate(new ExportSdsDeliveriesQuery(filter, format)).IsValid);
    }

    /// <summary>The catalogue filters name existing classes and packing groups.</summary>
    [Fact]
    public void CatalogFilters_AreValidated()
    {
        var result = new ListAdrUnCatalogQueryValidator().Validate(new ListAdrUnCatalogQuery(new string('x', 101), "10", "IV", new string('D', 13), Page: null, PerPage: null));

        Assert.Equal(["hazard_class", "packing_group", "q", "tunnel_code"], result.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
    }
}

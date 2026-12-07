// <copyright file="CountryVatFormsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.CountryReturns;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class CountryVatFormsTests
{
    [Theory]
    [InlineData(CountryVatForms.Ustva, "DE")]
    [InlineData(CountryVatForms.Modelo303, "ES")]
    [InlineData(CountryVatForms.Modelo390, "ES")]
    [InlineData(CountryVatForms.Ca3, "FR")]
    public void CountryOf_NamesTheCountryOfTheForm(string form, string country) =>
        Assert.Equal(country, CountryVatForms.CountryOf(form));

    [Fact]
    public void CountryOf_RefusesAnUnknownForm() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => CountryVatForms.CountryOf("f24"));
}

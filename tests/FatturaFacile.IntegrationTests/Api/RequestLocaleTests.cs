// <copyright file="RequestLocaleTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class RequestLocaleTests
{
    [Fact]
    public void Current_ResolvesTheUiCultureOfTheRequest()
    {
        var previous = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("de-CH");

            Assert.Equal("de", RequestLocale.Current().Language);
        }
        finally
        {
            CultureInfo.CurrentUICulture = previous;
        }
    }

    [Fact]
    public void Current_FallsBackToTheDefaultForAnUnsupportedCulture()
    {
        var previous = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("ja-JP");

            Assert.Equal(LocaleCode.Default, RequestLocale.Current());
        }
        finally
        {
            CultureInfo.CurrentUICulture = previous;
        }
    }
}

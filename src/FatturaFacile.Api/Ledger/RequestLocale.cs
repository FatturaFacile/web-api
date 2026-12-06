// <copyright file="RequestLocale.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.Api.Ledger;

/// <summary>
/// The locale of the current request (Laravel "app()->getLocale()"): the UI culture the request localization middleware set.
/// </summary>
public static class RequestLocale
{
    /// <summary>
    /// Gets the supported locale that best matches the UI culture of the request.
    /// </summary>
    /// <returns>The locale; the default locale when the culture is not supported.</returns>
    public static LocaleCode Current() =>
        LocaleCode.ResolveBestMatch(CultureInfo.CurrentUICulture.Name) ?? LocaleCode.Default;
}

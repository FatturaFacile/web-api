// <copyright file="LocaleRequestCultureProvider.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Claims;
using FatturaFacile.Domain.ValueObjects;
using FatturaFacile.Infrastructure.Identity;
using Microsoft.AspNetCore.Localization;

namespace FatturaFacile.Api.Localization;

/// <summary>
/// Picks the request culture (Laravel "SetLocale" parity): the "X-Language-Code" header first, then the locale of the
/// authenticated user. Values are matched to the supported locales ("it" becomes "it-CH", "de-DE" becomes "de-CH").
/// "Accept-Language" is handled by the next provider.
/// </summary>
public sealed class LocaleRequestCultureProvider : RequestCultureProvider
{
    /// <summary>
    /// The request header naming the language.
    /// </summary>
    public const string HeaderName = "X-Language-Code";

    /// <summary>
    /// Resolves the culture of a request.
    /// </summary>
    /// <param name="context">The HTTP context.</param>
    /// <returns>The supported locale, or <see langword="null"/> when none applies.</returns>
    public static LocaleCode? Resolve(HttpContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        return LocaleCode.ResolveBestMatch(context.Request.Headers[HeaderName])
            ?? LocaleCode.ResolveBestMatch(context.User.FindFirstValue(FatturaFacileClaimTypes.Locale));
    }

    /// <inheritdoc/>
    public override Task<ProviderCultureResult?> DetermineProviderCultureResult(HttpContext httpContext)
    {
        var locale = Resolve(httpContext);
        return Task.FromResult(locale is null ? null : new ProviderCultureResult(locale.Value));
    }
}

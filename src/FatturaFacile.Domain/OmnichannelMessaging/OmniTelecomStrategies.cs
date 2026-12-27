// <copyright file="OmniTelecomStrategies.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.OmnichannelMessaging;

/// <summary>Picks the strategy of a recipient.</summary>
public static class OmniTelecomStrategies
{
    private static readonly OmniSwissTelecomStrategy Swiss = new();

    private static readonly OmniItalianTelecomStrategy Italian = new();

    private static readonly OmniInternationalTelecomStrategy International = new();

    /// <summary>Picks by the country prefix of the number or, without a number, by the country of the company.</summary>
    /// <param name="phoneE164">The number.</param>
    /// <param name="tenantCountry">The country of the company.</param>
    /// <returns>The strategy.</returns>
    public static IOmniTelecomStrategy Resolve(string? phoneE164, string? tenantCountry)
    {
        IOmniTelecomStrategy abroad = Matches(phoneE164, tenantCountry, "+39", "IT") ? Italian : International;
        return Matches(phoneE164, tenantCountry, "+41", "CH") ? Swiss : abroad;
    }

    private static bool Matches(string? phone, string? country, string prefix, string expected) =>
        phone is null ? string.Equals(country, expected, StringComparison.OrdinalIgnoreCase) : phone.StartsWith(prefix, StringComparison.Ordinal);
}

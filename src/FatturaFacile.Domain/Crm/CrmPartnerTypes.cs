// <copyright file="CrmPartnerTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Crm;

/// <summary>The types of partner.</summary>
public static class CrmPartnerTypes
{
    /// <summary>The "reseller" value.</summary>
    public const string Reseller = "reseller";

    /// <summary>The "referral" value.</summary>
    public const string Referral = "referral";

    /// <summary>The "distributor" value.</summary>
    public const string Distributor = "distributor";

    /// <summary>The "integrator" value.</summary>
    public const string Integrator = "integrator";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Reseller, Referral, Distributor, Integrator];
}

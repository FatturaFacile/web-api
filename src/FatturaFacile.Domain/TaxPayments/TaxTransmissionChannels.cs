// <copyright file="TaxTransmissionChannels.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.TaxPayments;

/// <summary>How an F24 is transmitted.</summary>
public static class TaxTransmissionChannels
{
    /// <summary>Home banking (CBI).</summary>
    public const string CbiHomeBanking = "cbi_home_banking";

    /// <summary>Agenzia delle Entrate (Entratel).</summary>
    public const string AdeF24Entratel = "ade_f24_entratel";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [CbiHomeBanking, AdeF24Entratel];
}

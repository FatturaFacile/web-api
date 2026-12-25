// <copyright file="RecipientRegimes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.WithholdingRecipients;

/// <summary>Tax regimes of a payee of commissions, royalties or special compensations.</summary>
public static class RecipientRegimes
{
    /// <summary>Commercial agents (Art. 25-bis).</summary>
    public const string Agent25Bis = "agent_25bis";

    /// <summary>Copyright and royalties.</summary>
    public const string AuthorRoyalty = "author_royalty";

    /// <summary>Occasional self-employment.</summary>
    public const string OccasionalWorker = "occasional_worker";

    /// <summary>Amateur sports work.</summary>
    public const string AmateurSports = "amateur_sports";

    /// <summary>Non-resident artists, athletes and speakers in Switzerland.</summary>
    public const string SwissForeignArtist = "swiss_foreign_artist";

    /// <summary>Swiss minor wages.</summary>
    public const string SwissDeMinimis = "swiss_de_minimis";

    /// <summary>Gets all regimes.</summary>
    public static IReadOnlyList<string> All { get; } = [Agent25Bis, AuthorRoyalty, OccasionalWorker, AmateurSports, SwissForeignArtist, SwissDeMinimis];

    /// <summary>Gets the jurisdiction of a regime.</summary>
    /// <param name="regime">The regime.</param>
    /// <returns>The jurisdiction.</returns>
    public static string Jurisdiction(string regime) =>
        string.Equals(regime, SwissForeignArtist, StringComparison.Ordinal) || string.Equals(regime, SwissDeMinimis, StringComparison.Ordinal)
            ? RecipientJurisdictions.Switzerland
            : RecipientJurisdictions.Italy;

    /// <summary>Gets the currency of a regime.</summary>
    /// <param name="regime">The regime.</param>
    /// <returns>The ISO currency code.</returns>
    public static string Currency(string regime) =>
        string.Equals(Jurisdiction(regime), RecipientJurisdictions.Italy, StringComparison.Ordinal) ? "EUR" : "CHF";

    /// <summary>Gets the default CU causal; it depends on the Enasarco mandate for agents and Swiss payees have none.</summary>
    /// <param name="regime">The regime.</param>
    /// <param name="mandate">The Enasarco mandate.</param>
    /// <returns>The causal, or <see langword="null"/>.</returns>
    public static string? DefaultCuCausal(string regime, string? mandate = null) => regime switch
    {
        Agent25Bis => string.Equals(mandate, EnasarcoMandates.Pluri, StringComparison.Ordinal) ? "R" : "Q",
        AuthorRoyalty => "B",
        OccasionalWorker or AmateurSports => "M",
        _ => null,
    };
}

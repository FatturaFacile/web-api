// <copyright file="DepositResolutions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DownPayments;

/// <summary>
/// The three legal paths a held deposit can take.
/// </summary>
public static class DepositResolutions
{
    /// <summary>Imputed to the price.</summary>
    public const string ImputeToPrice = "impute_to_price";

    /// <summary>Forfeited on breach.</summary>
    public const string ForfeitBreach = "forfeit_breach";

    /// <summary>Refunded.</summary>
    public const string Refund = "refund";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [ImputeToPrice, ForfeitBreach, Refund];
}

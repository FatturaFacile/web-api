// <copyright file="ItalianVatF24Statuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ItalianVat;

/// <summary>
/// The statuses of an F24 payment.
/// </summary>
public static class ItalianVatF24Statuses
{
    /// <summary>Nothing was paid.</summary>
    public const string Due = "due";

    /// <summary>Paid in part.</summary>
    public const string Partial = "partial";

    /// <summary>Paid in full.</summary>
    public const string Paid = "paid";

    /// <summary>More than due was paid.</summary>
    public const string Overpaid = "overpaid";
}

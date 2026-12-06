// <copyright file="SubledgerStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The statuses of an open item of the customer and supplier subledgers.
/// </summary>
public static class SubledgerStatuses
{
    /// <summary>
    /// The item is open.
    /// </summary>
    public const string Open = "open";

    /// <summary>
    /// The item is partially settled.
    /// </summary>
    public const string Partial = "partial";

    /// <summary>
    /// The item is settled.
    /// </summary>
    public const string Settled = "settled";

    /// <summary>
    /// The maximum length of a status.
    /// </summary>
    public const int MaxLength = 30;

    /// <summary>
    /// The default currency of an item (the column default of Laravel).
    /// </summary>
    public const string DefaultCurrency = "EUR";

    /// <summary>
    /// The length of a currency code.
    /// </summary>
    public const int CurrencyLength = 3;
}

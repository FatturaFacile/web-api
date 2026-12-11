// <copyright file="CreditNoteModes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// How a credit note against an advance invoice states what it takes back.
/// </summary>
public static class CreditNoteModes
{
    /// <summary>Everything still open of the advance.</summary>
    public const string Total = "total";

    /// <summary>A gross amount, split over the VAT rates of the advance.</summary>
    public const string Amount = "amount";

    /// <summary>A net amount per VAT rate.</summary>
    public const string Lines = "lines";

    /// <summary>Gets every mode.</summary>
    public static IReadOnlyList<string> All { get; } = [Total, Amount, Lines];
}

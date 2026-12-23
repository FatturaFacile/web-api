// <copyright file="FdrItemMatchStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.PagoPaEbillHub;

/// <summary>How a payment line of a flow of the settlement relates to the debt positions.</summary>
public static class FdrItemMatchStatuses
{
    /// <summary>No debt position carries the payment identifier.</summary>
    public const string Unmatched = "unmatched";

    /// <summary>A debt position or installment carries it, and the amount is the one owed.</summary>
    public const string Matched = "matched";

    /// <summary>A debt position or installment carries it, and the amount differs.</summary>
    public const string Mismatch = "amount_mismatch";

    /// <summary>The payment was revoked by the payment service provider.</summary>
    public const string Revoked = "revoked";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Unmatched, Matched, Mismatch, Revoked];
}

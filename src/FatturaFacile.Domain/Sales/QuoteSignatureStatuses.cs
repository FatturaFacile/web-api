// <copyright file="QuoteSignatureStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// The statuses of a <see cref="QuoteSignatureRequest"/>.
/// </summary>
public static class QuoteSignatureStatuses
{
    /// <summary>
    /// The link waits for the customer.
    /// </summary>
    public const string Pending = "pending";

    /// <summary>
    /// The customer signed.
    /// </summary>
    public const string SignedOnline = "signed";

    /// <summary>
    /// The customer asked changes instead of signing.
    /// </summary>
    public const string ChangesRequested = "changes_requested";

    /// <summary>
    /// The company revoked the link.
    /// </summary>
    public const string Revoked = "revoked";

    /// <summary>
    /// The signature type of a hand-drawn signature.
    /// </summary>
    public const string Drawn = "drawn";

    /// <summary>
    /// The signature type of a typed name.
    /// </summary>
    public const string Typed = "typed";
}

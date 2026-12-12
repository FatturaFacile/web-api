// <copyright file="SddMandateEventTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Treasury;

/// <summary>The entries of the consent log of a mandate.</summary>
public static class SddMandateEventTypes
{
    /// <summary>Signature.</summary>
    public const string Consent = "consent";

    /// <summary>Amendment.</summary>
    public const string Amended = "amended";

    /// <summary>Suspension.</summary>
    public const string Suspended = "suspended";

    /// <summary>Reactivation.</summary>
    public const string Reactivated = "reactivated";

    /// <summary>Revocation.</summary>
    public const string Revoked = "revoked";

    /// <summary>Expiry.</summary>
    public const string Expired = "expired";

    /// <summary>Signed document attached.</summary>
    public const string DocumentAttached = "document_attached";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Consent, Amended, Suspended, Reactivated, Revoked, Expired, DocumentAttached];
}

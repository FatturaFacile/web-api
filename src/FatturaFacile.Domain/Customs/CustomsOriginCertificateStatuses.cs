// <copyright file="CustomsOriginCertificateStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Customs;

/// <summary>The states of an origin certificate.</summary>
public static class CustomsOriginCertificateStatuses
{
    /// <summary>Valid until it expires.</summary>
    public const string Issued = "issued";

    /// <summary>Withdrawn.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>Replaced by a new one.</summary>
    public const string Replaced = "replaced";

    /// <summary>Gets every status.</summary>
    public static IReadOnlyList<string> All { get; } = [Issued, Cancelled, Replaced];
}

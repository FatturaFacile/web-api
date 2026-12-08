// <copyright file="SdiNotificationTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sdi;

/// <summary>
/// The SDI receipt codes.
/// </summary>
public static class SdiNotificationTypes
{
    /// <summary>Rejection (notifica di scarto).</summary>
    public const string Ns = "NS";

    /// <summary>Delivery receipt.</summary>
    public const string Rc = "RC";

    /// <summary>Failed delivery.</summary>
    public const string Mc = "MC";

    /// <summary>Outcome of a public administration.</summary>
    public const string Ne = "NE";

    /// <summary>Deadline passed.</summary>
    public const string Dt = "DT";

    /// <summary>Attestation of transmission.</summary>
    public const string At = "AT";

    /// <summary>Metadata notice.</summary>
    public const string Mt = "MT";

    /// <summary>
    /// Gets every receipt code.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [Ns, Rc, Mc, Ne, Dt, At, Mt];
}

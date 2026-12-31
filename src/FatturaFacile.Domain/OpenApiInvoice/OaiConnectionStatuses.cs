// <copyright file="OaiConnectionStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.OpenApiInvoice;

/// <summary>The outcomes of a connection test.</summary>
public static class OaiConnectionStatuses
{
    /// <summary>Never tested, or changed since.</summary>
    public const string Unknown = "unknown";

    /// <summary>Reachable and authenticated.</summary>
    public const string Connected = "connected";

    /// <summary>Failed.</summary>
    public const string Failed = "failed";
}

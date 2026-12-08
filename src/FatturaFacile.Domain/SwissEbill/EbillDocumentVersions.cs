// <copyright file="EbillDocumentVersions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.SwissEbill;

/// <summary>
/// The invoice formats an issuer sends.
/// </summary>
public static class EbillDocumentVersions
{
    /// <summary>ebInterface 6.1.</summary>
    public const string EbInterface61 = "ebInterface 6.1";

    /// <summary>The SIX eBill XML.</summary>
    public const string SixEbillXml = "SIX eBill XML";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [EbInterface61, SixEbillXml];
}

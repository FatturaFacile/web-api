// <copyright file="LocalSealPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>The text the local seal protects: it ties a hash to a company and a document.</summary>
public static class LocalSealPayload
{
    /// <summary>Builds the payload.</summary>
    /// <param name="tenantId">The company.</param>
    /// <param name="documentId">The document.</param>
    /// <param name="sha256">The hash of the content.</param>
    /// <returns>The payload.</returns>
    public static string Build(Guid tenantId, Guid documentId, string sha256) =>
        string.Join('|', "fattura-facile.seal.v1", tenantId.ToString("N", CultureInfo.InvariantCulture), documentId.ToString("N", CultureInfo.InvariantCulture), sha256);
}

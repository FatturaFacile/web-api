// <copyright file="IAttachmentTextExtractor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// Extracts the text of an attachment for the search and the analysis.
/// </summary>
public interface IAttachmentTextExtractor
{
    /// <summary>Extracts the text; unsupported, oversized and damaged files give null.</summary>
    /// <param name="fileName">The file name.</param>
    /// <param name="mimeType">The media type.</param>
    /// <param name="content">The bytes.</param>
    /// <returns>The text or null.</returns>
    public string? Extract(string fileName, string mimeType, byte[] content);
}

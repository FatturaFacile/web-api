// <copyright file="StoredRfqFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// A file that was written to the RFQ file store.
/// </summary>
/// <param name="FileName">The sanitized file name.</param>
/// <param name="MimeType">The MIME type.</param>
/// <param name="SizeBytes">The size in bytes.</param>
/// <param name="Path">The relative storage path.</param>
/// <param name="Sha256">The SHA-256 of the content (lowercase hexadecimal).</param>
public sealed record StoredRfqFile(string FileName, string MimeType, long SizeBytes, string Path, string Sha256);

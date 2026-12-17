// <copyright file="EvidenceDownload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.Evidence;

/// <summary>A stored evidence file ready to be served.</summary>
/// <param name="FileName">The original name.</param>
/// <param name="MimeType">The content type.</param>
/// <param name="Content">The content.</param>
public sealed record EvidenceDownload(string FileName, string MimeType, ReadOnlyMemory<byte> Content);

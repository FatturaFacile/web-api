// <copyright file="ManifestDocumentFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Manifests;

/// <summary>
/// The printable manifest, as HTML text or as a PDF file.
/// </summary>
/// <param name="Html">The HTML, when asked for.</param>
/// <param name="Pdf">The PDF bytes otherwise.</param>
/// <param name="FileName">The name of the PDF file.</param>
public sealed record ManifestDocumentFile(string? Html, ReadOnlyMemory<byte> Pdf, string FileName);

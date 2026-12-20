// <copyright file="PrintAttachment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>A file embedded in the PDF (the FatturaPA XML of an invoice).</summary>
/// <param name="FileName">The file name.</param>
/// <param name="MimeType">The media type.</param>
/// <param name="Content">The bytes.</param>
public sealed record PrintAttachment(string FileName, string MimeType, ReadOnlyMemory<byte> Content);

// <copyright file="ItalianVatExportFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ItalianVat;

/// <summary>
/// A downloadable file of the Italian VAT endpoints.
/// </summary>
/// <param name="FileName">The file name.</param>
/// <param name="ContentType">The content type.</param>
/// <param name="Content">The content.</param>
public sealed record ItalianVatExportFile(string FileName, string ContentType, ReadOnlyMemory<byte> Content);

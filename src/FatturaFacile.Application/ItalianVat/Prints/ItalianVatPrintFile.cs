// <copyright file="ItalianVatPrintFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ItalianVat.Prints;

/// <summary>
/// A downloadable PDF.
/// </summary>
/// <param name="FileName">The file name.</param>
/// <param name="Content">The bytes.</param>
public sealed record ItalianVatPrintFile(string FileName, ReadOnlyMemory<byte> Content);

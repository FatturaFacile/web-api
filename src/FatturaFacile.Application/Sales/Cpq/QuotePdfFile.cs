// <copyright file="QuotePdfFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// A rendered quote PDF.
/// </summary>
/// <param name="Content">The bytes of the PDF.</param>
/// <param name="FileName">The file name.</param>
public sealed record QuotePdfFile(ReadOnlyMemory<byte> Content, string FileName);

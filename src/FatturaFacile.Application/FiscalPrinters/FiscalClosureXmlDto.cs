// <copyright file="FiscalClosureXmlDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>A Z report file.</summary>
/// <param name="FileName">The file name.</param>
/// <param name="Content">The XML.</param>
public sealed record FiscalClosureXmlDto(string FileName, string Content);

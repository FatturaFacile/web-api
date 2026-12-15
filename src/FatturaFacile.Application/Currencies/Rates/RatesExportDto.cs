// <copyright file="RatesExportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Currencies.Rates;

/// <summary>An exported file.</summary>
/// <param name="FileName">The name.</param>
/// <param name="ContentType">The media type.</param>
/// <param name="Content">The bytes.</param>
public sealed record RatesExportDto(string FileName, string ContentType, ReadOnlyMemory<byte> Content);

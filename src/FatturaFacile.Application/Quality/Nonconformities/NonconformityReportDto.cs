// <copyright file="NonconformityReportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.Nonconformities;

/// <summary>A printable report.</summary>
/// <param name="FileName">The name of the file.</param>
/// <param name="Content">The PDF bytes.</param>
public sealed record NonconformityReportDto(string FileName, ReadOnlyMemory<byte> Content);

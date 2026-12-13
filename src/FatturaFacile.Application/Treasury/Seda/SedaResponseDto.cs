// <copyright file="SedaResponseDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.Seda;

/// <summary>The result of recording an answer: a file import or one request.</summary>
/// <param name="Import">The counts of a file import.</param>
/// <param name="Message">The request answered by hand.</param>
public sealed record SedaResponseDto(SedaImportDto? Import, SedaMessageDto? Message);

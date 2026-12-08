// <copyright file="ItalianVatRegisterDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ItalianVat.Registers;

/// <summary>
/// A sectional with its lines of a period and their totals.
/// </summary>
/// <param name="Section">The sectional.</param>
/// <param name="Entries">The lines in protocol order.</param>
/// <param name="ByRate">The totals per rate.</param>
/// <param name="ByNature">The totals per nature.</param>
/// <param name="Totals">The grand totals.</param>
public sealed record ItalianVatRegisterDto(
    ItalianVatRegisterSectionDto Section,
    IReadOnlyList<ItalianVatRegisterEntryDto> Entries,
    IReadOnlyList<ItalianVatRateTotalDto> ByRate,
    IReadOnlyList<ItalianVatNatureTotalDto> ByNature,
    ItalianVatRegisterSumDto Totals);

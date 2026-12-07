// <copyright file="GeneralLedgerExportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.GeneralLedgerBook;

/// <summary>
/// The whole general ledger listing of a period, as JSON.
/// </summary>
/// <param name="Entries">Every line.</param>
/// <param name="Totals">The totals.</param>
public sealed record GeneralLedgerExportDto(IReadOnlyList<GeneralLedgerEntryDto> Entries, GeneralLedgerTotalsDto Totals);

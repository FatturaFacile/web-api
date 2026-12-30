// <copyright file="CustomsReconciliationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs.Assessments;

/// <summary>The assessments of a period compared with the ledger.</summary>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
/// <param name="AssessedTotal">What customs assessed.</param>
/// <param name="LedgerTotal">What the ledger holds.</param>
/// <param name="Difference">Assessed less ledger.</param>
/// <param name="Lines">The documents.</param>
public sealed record CustomsReconciliationDto(DateOnly From, DateOnly To, decimal AssessedTotal, decimal LedgerTotal, decimal Difference, IReadOnlyList<CustomsReconciliationLineDto> Lines);

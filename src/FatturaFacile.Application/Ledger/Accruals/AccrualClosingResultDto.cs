// <copyright file="AccrualClosingResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Accruals;

/// <summary>
/// The outcome of the year-end closing run of the accruals: what was posted, skipped and refused, and the reversals when asked.
/// </summary>
/// <param name="CutoffDate">The cut-off date.</param>
/// <param name="ReversalDate">The reversal date.</param>
/// <param name="Posted">The items whose closing entry was posted.</param>
/// <param name="Skipped">The items that were skipped.</param>
/// <param name="Failed">The items whose entry was refused.</param>
/// <param name="Reversals">The reversals, empty unless they were asked for.</param>
public sealed record AccrualClosingResultDto(
    string CutoffDate,
    string ReversalDate,
    IReadOnlyList<ClosedAccrualDto> Posted,
    IReadOnlyList<ClosingSkipDto> Skipped,
    IReadOnlyList<ClosingFailureDto> Failed,
    AccrualReversalsDto Reversals);

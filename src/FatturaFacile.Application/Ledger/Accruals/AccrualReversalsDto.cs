// <copyright file="AccrualReversalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Accruals;

/// <summary>
/// The outcome of a reversal run: what was reversed, skipped and refused.
/// </summary>
/// <param name="Reversed">The accruals that were reversed.</param>
/// <param name="Skipped">The accruals that were skipped.</param>
/// <param name="Failed">The accruals whose reversal was refused.</param>
public sealed record AccrualReversalsDto(
    IReadOnlyList<ReversedAccrualDto> Reversed,
    IReadOnlyList<ReversalSkipDto> Skipped,
    IReadOnlyList<ReversalFailureDto> Failed);

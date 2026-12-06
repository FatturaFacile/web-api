// <copyright file="YearEndWorkflowStatusDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Closing;

/// <summary>
/// The status of the 4-stage year-end closing workflow of a fiscal year in a ledger book.
/// </summary>
/// <param name="FiscalYearId">The fiscal year.</param>
/// <param name="YearCode">The year code.</param>
/// <param name="YearStatus">The status of the year.</param>
/// <param name="Ledger">The book code: "01" statutory, "02" tax or "03" ifrs.</param>
/// <param name="LedgerType">The book type: "statutory", "tax" or "ifrs".</param>
/// <param name="Stages">The four stages.</param>
/// <param name="NextStage">The number of the next stage to run, or <see langword="null"/> when all are completed.</param>
/// <param name="IsComplete">Whether all stages are completed.</param>
public sealed record YearEndWorkflowStatusDto(
    Guid FiscalYearId,
    string YearCode,
    string YearStatus,
    string Ledger,
    string LedgerType,
    IReadOnlyList<YearEndStageDto> Stages,
    int? NextStage,
    bool IsComplete);

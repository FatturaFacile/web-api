// <copyright file="SwissVatFlowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SwissVat.Returns;

/// <summary>
/// The filing flow of a Swiss VAT return ("GET /api/v1/swiss-vat/returns/{id}/flow"): which steps are done, which comes next and
/// whether the return can be finalized.
/// </summary>
/// <param name="SwissVatReturnId">The return.</param>
/// <param name="Status">The status of the return.</param>
/// <param name="Steps">The steps, in order.</param>
/// <param name="CurrentStep">The first step that is pending, or <see langword="null"/> when all are done.</param>
/// <param name="CanFinalize">Whether the return can be finalized now.</param>
/// <param name="PendingBezugsteuer">The number of reverse-charge entries of the period that await a decision.</param>
public sealed record SwissVatFlowDto(
    Guid SwissVatReturnId,
    string Status,
    IReadOnlyList<SwissVatFlowStepDto> Steps,
    string? CurrentStep,
    bool CanFinalize,
    int PendingBezugsteuer);

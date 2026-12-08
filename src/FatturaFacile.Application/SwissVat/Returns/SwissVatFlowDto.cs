// <copyright file="SwissVatFlowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SwissVat.Returns;

/// <summary>
/// The status of the declaration flow of a return.
/// </summary>
/// <param name="ReturnId">The return.</param>
/// <param name="PeriodLabel">The period.</param>
/// <param name="Form">The ESTV form.</param>
/// <param name="Status">The status of the return.</param>
/// <param name="CurrentStep">The first open step, if any.</param>
/// <param name="NextAction">The action that completes the current step, if any.</param>
/// <param name="Steps">The steps.</param>
public sealed record SwissVatFlowDto(
    Guid ReturnId,
    string PeriodLabel,
    string? Form,
    string Status,
    string? CurrentStep,
    string? NextAction,
    IReadOnlyList<SwissVatFlowStepDto> Steps);

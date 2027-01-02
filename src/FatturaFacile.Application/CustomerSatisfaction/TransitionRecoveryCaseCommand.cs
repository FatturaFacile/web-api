// <copyright file="TransitionRecoveryCaseCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// Moves a recovery case through its workflow.
/// </summary>
/// <param name="Id">The case.</param>
/// <param name="Status">The wanted status.</param>
/// <param name="RootCauseCode">The root cause.</param>
/// <param name="ResolutionSummary">The resolution.</param>
public sealed record TransitionRecoveryCaseCommand(Guid Id, string? Status, string? RootCauseCode, string? ResolutionSummary)
    : IRequest<RecoveryCaseDto>;

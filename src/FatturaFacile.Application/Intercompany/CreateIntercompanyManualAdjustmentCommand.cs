// <copyright file="CreateIntercompanyManualAdjustmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Adds a manual adjustment to a run.
/// </summary>
/// <param name="RunId">The consolidation run.</param>
public sealed record CreateIntercompanyManualAdjustmentCommand(Guid RunId) : IRequest<IntercompanyManualAdjustmentDto>
{
    /// <summary>Gets the document reference.</summary>
    public string? Reference { get; init; }

    /// <summary>Gets the reason.</summary>
    public string? Reason { get; init; }

    /// <summary>Gets the lines.</summary>
    public IReadOnlyList<IntercompanyManualLineInput>? Lines { get; init; }
}

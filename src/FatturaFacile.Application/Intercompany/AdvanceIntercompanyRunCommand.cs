// <copyright file="AdvanceIntercompanyRunCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Moves a consolidation run to another status.
/// </summary>
/// <param name="RunId">The consolidation run.</param>
public sealed record AdvanceIntercompanyRunCommand(Guid RunId) : IRequest<IntercompanyRunWorkflowDto>
{
    /// <summary>Gets the target status.</summary>
    public string? To { get; init; }

    /// <summary>Gets the version the caller saw.</summary>
    public int? ExpectedVersion { get; init; }
}

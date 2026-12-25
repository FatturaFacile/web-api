// <copyright file="ReopenIntercompanyRunCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Reopens a locked or posted consolidation run.
/// </summary>
/// <param name="RunId">The consolidation run.</param>
public sealed record ReopenIntercompanyRunCommand(Guid RunId) : IRequest<IntercompanyRunWorkflowDto>
{
    /// <summary>Gets the reason.</summary>
    public string? Reason { get; init; }

    /// <summary>Gets the version the caller saw.</summary>
    public int? ExpectedVersion { get; init; }
}

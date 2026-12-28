// <copyright file="GetIntercompanyStatementsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Reads the consolidated statements of a run.
/// </summary>
/// <param name="RunId">The consolidation run.</param>
public sealed record GetIntercompanyStatementsQuery(Guid RunId) : IRequest<IntercompanyStatementsDto>
{
    /// <summary>Gets the reporting standard.</summary>
    public string? Standard { get; init; }

    /// <summary>Gets which statements are asked.</summary>
    public string? Statement { get; init; }
}

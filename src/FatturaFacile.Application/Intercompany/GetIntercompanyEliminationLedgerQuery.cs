// <copyright file="GetIntercompanyEliminationLedgerQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Reads the elimination journal of a run.
/// </summary>
/// <param name="RunId">The consolidation run.</param>
public sealed record GetIntercompanyEliminationLedgerQuery(Guid RunId) : IRequest<IntercompanyEliminationLedgerDto>
{
    /// <summary>Gets the elimination type to keep.</summary>
    public string? Type { get; init; }

    /// <summary>Gets the entity to keep.</summary>
    public Guid? EntityTenantId { get; init; }
}

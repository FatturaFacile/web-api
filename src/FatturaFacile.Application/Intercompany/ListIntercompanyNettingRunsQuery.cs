// <copyright file="ListIntercompanyNettingRunsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Lists the netting runs of a group, the newest first.
/// </summary>
/// <param name="GroupId">The group.</param>
public sealed record ListIntercompanyNettingRunsQuery(Guid GroupId) : IRequest<IReadOnlyList<IntercompanyNettingRunDto>>
{
    /// <summary>Gets the status filter.</summary>
    public string? Status { get; init; }
}

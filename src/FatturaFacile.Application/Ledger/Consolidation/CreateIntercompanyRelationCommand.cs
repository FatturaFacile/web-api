// <copyright file="CreateIntercompanyRelationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Adds an intercompany relation between two members of a group (Laravel "ConsolidationGroupController@storeRelation").
/// </summary>
/// <param name="GroupId">The group.</param>
public sealed record CreateIntercompanyRelationCommand(Guid GroupId) : ICommand<IntercompanyRelationDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the tenant of the first company.
    /// </summary>
    public Guid? EntityATenantId { get; init; }

    /// <summary>
    /// Gets the tenant of the second company (different from the first).
    /// </summary>
    public Guid? EntityBTenantId { get; init; }

    /// <summary>
    /// Gets the tolerance, 0 or more with at most four decimals; none means 0.01.
    /// </summary>
    public decimal? ToleranceAmount { get; init; }

    /// <summary>
    /// Gets the currency, three capital letters.
    /// </summary>
    public string? Currency { get; init; }

    /// <summary>
    /// Gets the description (at most 5000 characters).
    /// </summary>
    public string? Description { get; init; }
}

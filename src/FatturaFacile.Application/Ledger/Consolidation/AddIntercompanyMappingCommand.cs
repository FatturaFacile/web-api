// <copyright file="AddIntercompanyMappingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Adds an account mapping to an intercompany relation (Laravel "ConsolidationGroupController@storeMapping").
/// </summary>
/// <param name="RelationId">The relation.</param>
public sealed record AddIntercompanyMappingCommand(Guid RelationId) : ICommand<IntercompanyRelationDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the mapping type: receivable_payable, revenue_cost or investment_equity.
    /// </summary>
    public string? MappingType { get; init; }

    /// <summary>
    /// Gets the account of the first company.
    /// </summary>
    public Guid? AccountAId { get; init; }

    /// <summary>
    /// Gets the account of the second company.
    /// </summary>
    public Guid? AccountBId { get; init; }
}

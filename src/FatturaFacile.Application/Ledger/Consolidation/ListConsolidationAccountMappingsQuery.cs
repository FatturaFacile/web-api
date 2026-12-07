// <copyright file="ListConsolidationAccountMappingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Lists the group account mappings of a group (Laravel "ConsolidationInputController@indexAccountMappings").
/// </summary>
/// <param name="GroupId">The group.</param>
public sealed record ListConsolidationAccountMappingsQuery(Guid GroupId) : IQuery<IReadOnlyList<ConsolidationAccountMappingDto>>;

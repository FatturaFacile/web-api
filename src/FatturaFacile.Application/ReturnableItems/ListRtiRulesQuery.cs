// <copyright file="ListRtiRulesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Lists the demurrage rules.</summary>
/// <param name="ContainerTypeId">The container type identifier.</param>
/// <param name="CounterpartyType">The counterparty type.</param>
/// <param name="CounterpartyId">The counterparty identifier.</param>
/// <param name="IsActive">The is active.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The per page.</param>
public sealed record ListRtiRulesQuery(Guid? ContainerTypeId, string? CounterpartyType, Guid? CounterpartyId, bool? IsActive, int Page, int PerPage) : IQuery<GridPagedResult<RtiRuleDto>>;

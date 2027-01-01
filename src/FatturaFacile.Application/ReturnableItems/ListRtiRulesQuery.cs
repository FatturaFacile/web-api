// <copyright file="ListRtiRulesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Lists the demurrage rules.</summary>
public sealed record ListRtiRulesQuery(Guid? ContainerTypeId, string? CounterpartyType, Guid? CounterpartyId, bool? IsActive, int Page, int PerPage) : IQuery<GridPagedResult<RtiRuleDto>>;

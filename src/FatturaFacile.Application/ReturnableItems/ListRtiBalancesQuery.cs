// <copyright file="ListRtiBalancesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Lists the custody balances.</summary>
public sealed record ListRtiBalancesQuery(string? CounterpartyType, Guid? CounterpartyId, Guid? ContainerTypeId, int Page, int PerPage) : IQuery<GridPagedResult<RtiBalanceDto>>;

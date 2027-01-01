// <copyright file="ListRtiBalancesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Lists the custody balances.</summary>
/// <param name="CounterpartyType">The counterparty type.</param>
/// <param name="CounterpartyId">The counterparty identifier.</param>
/// <param name="ContainerTypeId">The container type identifier.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The per page.</param>
public sealed record ListRtiBalancesQuery(string? CounterpartyType, Guid? CounterpartyId, Guid? ContainerTypeId, int Page, int PerPage) : IQuery<GridPagedResult<RtiBalanceDto>>;

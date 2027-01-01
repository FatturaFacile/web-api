// <copyright file="ListRtiDepositsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Lists the deposit entries.</summary>
/// <param name="CounterpartyType">The counterparty type.</param>
/// <param name="CounterpartyId">The counterparty identifier.</param>
/// <param name="EntryType">The entry type.</param>
/// <param name="ContainerTypeId">The container type identifier.</param>
/// <param name="From">The from.</param>
/// <param name="To">The to.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The per page.</param>
public sealed record ListRtiDepositsQuery(string? CounterpartyType, Guid? CounterpartyId, string? EntryType, Guid? ContainerTypeId, DateOnly? From, DateOnly? To, int Page, int PerPage) : IQuery<GridPagedResult<RtiDepositEntryDto>>;

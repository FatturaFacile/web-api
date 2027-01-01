// <copyright file="ListRtiDepositsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Lists the deposit entries.</summary>
public sealed record ListRtiDepositsQuery(string? CounterpartyType, Guid? CounterpartyId, string? EntryType, Guid? ContainerTypeId, DateOnly? From, DateOnly? To, int Page, int PerPage) : IQuery<GridPagedResult<RtiDepositEntryDto>>;

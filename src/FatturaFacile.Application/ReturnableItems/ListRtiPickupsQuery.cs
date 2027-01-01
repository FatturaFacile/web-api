// <copyright file="ListRtiPickupsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Lists the pickup requests.</summary>
/// <param name="Status">The status.</param>
/// <param name="OpenOnly">The open only.</param>
/// <param name="CounterpartyType">The counterparty type.</param>
/// <param name="CounterpartyId">The counterparty identifier.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The per page.</param>
public sealed record ListRtiPickupsQuery(string? Status, bool? OpenOnly, string? CounterpartyType, Guid? CounterpartyId, int Page, int PerPage) : IQuery<GridPagedResult<RtiPickupDto>>;

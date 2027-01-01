// <copyright file="ListRtiPickupsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Lists the pickup requests.</summary>
public sealed record ListRtiPickupsQuery(string? Status, bool? OpenOnly, string? CounterpartyType, Guid? CounterpartyId, int Page, int PerPage) : IQuery<GridPagedResult<RtiPickupDto>>;

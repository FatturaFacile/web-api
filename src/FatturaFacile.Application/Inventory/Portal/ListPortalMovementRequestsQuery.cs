// <copyright file="ListPortalMovementRequestsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Portal;

/// <summary>
/// Lists the movement requests of the customers, oldest first, with the grid protocol.
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">The status to keep, if any.</param>
public sealed record ListPortalMovementRequestsQuery(GridRequest Grid, string? Status) : IQuery<GridResult<PortalMovementRequestDto>>;

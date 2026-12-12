// <copyright file="ListWeighbridgeTicketsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Weighbridge;

/// <summary>
/// Lists the weighing tickets, the latest first weighing first.
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">The status to keep.</param>
public sealed record ListWeighbridgeTicketsQuery(GridRequest Grid, string? Status) : IQuery<GridResult<WeighbridgeTicketDto>>;

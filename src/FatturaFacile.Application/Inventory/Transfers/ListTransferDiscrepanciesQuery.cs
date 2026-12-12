// <copyright file="ListTransferDiscrepanciesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Transfers;

/// <summary>
/// Lists the shortages and damages of the transfer orders (the legacy "StockTransferController::discrepancies"), the latest first.
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">Keeps the discrepancies in this status, if given.</param>
public sealed record ListTransferDiscrepanciesQuery(GridRequest Grid, string? Status) : IQuery<GridResult<TransferDiscrepancyDto>>;

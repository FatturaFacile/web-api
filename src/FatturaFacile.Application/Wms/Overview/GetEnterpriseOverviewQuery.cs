// <copyright file="GetEnterpriseOverviewQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.Overview;

/// <summary>
/// Reads the command center overview ("GET /api/v1/wms/enterprise/overview").
/// </summary>
/// <param name="WarehouseId">The warehouse, as sent; the primary active one when empty.</param>
/// <param name="Days">The days of the dispatch trend (1 to 31), as sent; 7 when empty.</param>
public sealed record GetEnterpriseOverviewQuery(string? WarehouseId, string? Days) : IQuery<EnterpriseOverviewDto>;

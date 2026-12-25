// <copyright file="DssBoardPackContent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>What a board pack shows.</summary>
/// <param name="Overview">The overview.</param>
/// <param name="Bridge">The variance bridge.</param>
/// <param name="Customers">The profitability by customer.</param>
/// <param name="TenantName">The tenant.</param>
/// <param name="GeneratedOn">The day of generation.</param>
public sealed record DssBoardPackContent(DssOverviewDto Overview, DssBridgeDto Bridge, DssMatrixDto Customers, string TenantName, DateOnly GeneratedOn);

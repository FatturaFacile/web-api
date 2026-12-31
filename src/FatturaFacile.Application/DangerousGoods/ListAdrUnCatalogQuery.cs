// <copyright file="ListAdrUnCatalogQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Searches the UN catalogue.</summary>
/// <param name="Search">The Search.</param>
/// <param name="HazardClass">The HazardClass.</param>
/// <param name="PackingGroup">The PackingGroup.</param>
/// <param name="TunnelCode">The TunnelCode.</param>
/// <param name="Page">The Page.</param>
/// <param name="PerPage">The PerPage.</param>
public sealed record ListAdrUnCatalogQuery(string? Search, string? HazardClass, string? PackingGroup, string? TunnelCode, int? Page, int? PerPage) : IQuery<GridPagedResult<AdrUnCatalogEntryDto>>;

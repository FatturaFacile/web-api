// <copyright file="ListVendorRatingDashboardQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Every supplier with its current rating.</summary>
/// <param name="Search">Part of the name or code.</param>
/// <param name="Tier">A, B, C, BLOCKED or UNRATED.</param>
/// <param name="MinScore">Lowest score.</param>
/// <param name="MaxScore">Highest score.</param>
/// <param name="Sort">score, name, tier, delta or computed_at.</param>
/// <param name="Direction">asc or desc.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The page size.</param>
public sealed record ListVendorRatingDashboardQuery(string? Search, string? Tier, decimal? MinScore, decimal? MaxScore, string? Sort, string? Direction, int? Page, int? PerPage) : IRequest<VendorRatingDashboardDto>;

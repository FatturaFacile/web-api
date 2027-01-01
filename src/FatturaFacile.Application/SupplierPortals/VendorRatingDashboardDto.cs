// <copyright file="VendorRatingDashboardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A page of the dashboard with the distribution over all suppliers.</summary>
/// <param name="Page">The rows.</param>
/// <param name="Distribution">Suppliers per tier.</param>
public sealed record VendorRatingDashboardDto(GridPagedResult<VendorRatingRowDto> Page, VendorRatingDistributionDto Distribution);

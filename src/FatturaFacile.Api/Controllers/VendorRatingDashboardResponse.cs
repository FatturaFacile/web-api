// <copyright file="VendorRatingDashboardResponse.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SupplierPortals;

namespace FatturaFacile.Api.Controllers;

/// <summary>The dashboard envelope: the usual page plus the distribution over all suppliers.</summary>
/// <param name="Success">Whether it worked.</param>
/// <param name="Data">The rows.</param>
/// <param name="Meta">The pagination.</param>
/// <param name="Distribution">Suppliers per tier.</param>
public sealed record VendorRatingDashboardResponse(bool Success, IReadOnlyList<VendorRatingRowDto> Data, IReadOnlyDictionary<string, object?>? Meta, VendorRatingDistributionDto Distribution);

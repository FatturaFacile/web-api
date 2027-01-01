// <copyright file="GetVendorScorecardQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The scorecard of a supplier.</summary>
/// <param name="SupplierId">The supplier.</param>
public sealed record GetVendorScorecardQuery(Guid SupplierId) : IRequest<VendorScorecardDto>;

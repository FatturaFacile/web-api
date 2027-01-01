// <copyright file="GetSupplierRiskQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The risk of a supplier, recalculated.</summary>
/// <param name="SupplierId">The supplier.</param>
public sealed record GetSupplierRiskQuery(Guid SupplierId) : IRequest<SupplierRiskDetailDto>;

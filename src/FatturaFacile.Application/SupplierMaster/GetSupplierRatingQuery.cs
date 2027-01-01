// <copyright file="GetSupplierRatingQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>Reads the rating of a supplier, calculating the first one.</summary>
/// <param name="SupplierId">The supplier.</param>
public sealed record GetSupplierRatingQuery(Guid SupplierId) : IRequest<SupplierRatingView>;

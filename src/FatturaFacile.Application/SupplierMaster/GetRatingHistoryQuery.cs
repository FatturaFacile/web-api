// <copyright file="GetRatingHistoryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>Reads the last ratings of a supplier, oldest first.</summary>
/// <param name="SupplierId">The supplier.</param>
public sealed record GetRatingHistoryQuery(Guid SupplierId) : IRequest<IReadOnlyList<RatingHistoryDto>>;

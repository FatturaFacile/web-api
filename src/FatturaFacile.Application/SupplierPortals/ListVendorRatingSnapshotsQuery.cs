// <copyright file="ListVendorRatingSnapshotsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The rating history of a supplier, newest first.</summary>
/// <param name="SupplierId">The supplier.</param>
/// <param name="Trigger">EVENT, SCHEDULED or MANUAL.</param>
/// <param name="From">Earliest period end.</param>
/// <param name="To">Latest period end.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The page size.</param>
public sealed record ListVendorRatingSnapshotsQuery(Guid SupplierId, string? Trigger, DateOnly? From, DateOnly? To, int? Page, int? PerPage) : IRequest<GridPagedResult<VendorRatingSnapshotDto>>;

// <copyright file="RecalculateVendorRatingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Rates one supplier now.</summary>
/// <param name="SupplierId">The supplier.</param>
public sealed record RecalculateVendorRatingCommand(Guid SupplierId) : IRequest<VendorRatingSnapshotDto>;

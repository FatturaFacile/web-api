// <copyright file="RecalculateRatingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>Recalculates the rating of a supplier.</summary>
/// <param name="SupplierId">The supplier.</param>
public sealed record RecalculateRatingCommand(Guid SupplierId) : IRequest<VendorRatingResult>;

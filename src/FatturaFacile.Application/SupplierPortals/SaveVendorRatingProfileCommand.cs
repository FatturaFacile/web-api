// <copyright file="SaveVendorRatingProfileCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Changes the rating profile.</summary>
/// <param name="Input">The values.</param>
public sealed record SaveVendorRatingProfileCommand(VendorRatingProfileInput Input) : IRequest<VendorRatingProfileDto>;

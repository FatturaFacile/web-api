// <copyright file="GetVendorRatingProfileQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The rating profile, created with the default values on first read.</summary>
public sealed record GetVendorRatingProfileQuery : IRequest<VendorRatingProfileDto>;

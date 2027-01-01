// <copyright file="GetOwnVendorRatingQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The rating of the signed-in supplier.</summary>
/// <param name="Token">The session token.</param>
public sealed record GetOwnVendorRatingQuery(string? Token) : IRequest<OwnVendorRatingDto>;

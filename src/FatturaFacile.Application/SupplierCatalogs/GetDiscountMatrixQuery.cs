// <copyright file="GetDiscountMatrixQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Reads one discount rule.</summary>
/// <param name="Id">The id.</param>
public sealed record GetDiscountMatrixQuery(Guid Id) : IRequest<DiscountMatrixDto>;

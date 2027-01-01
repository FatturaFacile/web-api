// <copyright file="GetSupplierProfileQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>Reads the master data of a supplier.</summary>
/// <param name="SupplierId">The supplier.</param>
public sealed record GetSupplierProfileQuery(Guid SupplierId) : IRequest<SupplierProfileView>;

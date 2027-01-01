// <copyright file="SaveSupplierProfileCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>Saves the master data of a supplier.</summary>
/// <param name="SupplierId">The supplier.</param>
/// <param name="Input">The form.</param>
public sealed record SaveSupplierProfileCommand(Guid SupplierId, SupplierProfileInput Input) : IRequest<SupplierProfileView>;

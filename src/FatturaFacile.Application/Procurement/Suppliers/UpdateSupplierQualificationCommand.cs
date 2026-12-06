// <copyright file="UpdateSupplierQualificationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// Sets the qualification status of a supplier ("PUT /procurement/suppliers/{id}/qualification").
/// </summary>
/// <param name="SupplierId">The supplier.</param>
/// <param name="Input">The body of the request.</param>
public sealed record UpdateSupplierQualificationCommand(Guid SupplierId, SupplierQualificationInput Input) : ICommand<SupplierDto>, ITransactionalRequest;

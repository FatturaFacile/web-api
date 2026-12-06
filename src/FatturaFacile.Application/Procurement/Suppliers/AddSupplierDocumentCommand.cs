// <copyright file="AddSupplierDocumentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// Registers a qualification document of a supplier ("POST /procurement/suppliers/{id}/documents").
/// </summary>
/// <param name="SupplierId">The supplier.</param>
/// <param name="Input">The body of the request.</param>
public sealed record AddSupplierDocumentCommand(Guid SupplierId, SupplierDocumentInput Input) : ICommand<SupplierDocumentDto>, ITransactionalRequest;

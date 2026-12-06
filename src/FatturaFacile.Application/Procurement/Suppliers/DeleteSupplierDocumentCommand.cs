// <copyright file="DeleteSupplierDocumentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// Deletes a qualification document of a supplier ("DELETE /procurement/supplier-documents/{id}"); the record is kept as deleted.
/// </summary>
/// <param name="Id">The document.</param>
public sealed record DeleteSupplierDocumentCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;

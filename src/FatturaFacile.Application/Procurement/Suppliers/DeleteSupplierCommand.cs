// <copyright file="DeleteSupplierCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// Deletes a supplier ("DELETE /procurement/suppliers/{id}"); the record is kept as deleted.
/// </summary>
/// <param name="Id">The supplier.</param>
public sealed record DeleteSupplierCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;

// <copyright file="DeleteSupplierContractCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.SupplierContracts;

/// <summary>
/// Deletes a supplier contract that is not locked ("DELETE /procurement/contracts/{contract}"); the record is kept as deleted.
/// </summary>
/// <param name="Id">The contract.</param>
public sealed record DeleteSupplierContractCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;

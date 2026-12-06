// <copyright file="DeleteSupplierTermCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Removes a cash-discount agreement ("DELETE .../supplier-terms/{id}").
/// </summary>
/// <param name="Id">The agreement.</param>
public sealed record DeleteSupplierTermCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;

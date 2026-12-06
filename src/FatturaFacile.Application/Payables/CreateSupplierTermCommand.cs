// <copyright file="CreateSupplierTermCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Registers a cash-discount agreement with a supplier ("POST .../supplier-terms").
/// </summary>
/// <param name="Input">The body of the request.</param>
public sealed record CreateSupplierTermCommand(SupplierTermInput Input) : ICommand<SupplierTermDto>, ITransactionalRequest;

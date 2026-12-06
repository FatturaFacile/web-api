// <copyright file="CreateSupplierCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// Registers a supplier ("POST /procurement/suppliers").
/// </summary>
/// <param name="Input">The body of the request.</param>
public sealed record CreateSupplierCommand(SupplierInput Input) : ICommand<SupplierDto>, ITransactionalRequest;

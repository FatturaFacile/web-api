// <copyright file="UpdateSupplierCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// Changes a supplier ("PUT|PATCH /procurement/suppliers/{id}").
/// </summary>
/// <param name="Id">The supplier.</param>
/// <param name="Input">The body of the request.</param>
public sealed record UpdateSupplierCommand(Guid Id, SupplierInput Input) : ICommand<SupplierDto>, ITransactionalRequest;

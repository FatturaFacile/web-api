// <copyright file="CancelSupplierReturnCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.SupplierReturns;

/// <summary>
/// Cancels a draft return ("POST /api/v1/returns/supplier-returns/{id}/cancel").
/// </summary>
/// <param name="Id">The return.</param>
public sealed record CancelSupplierReturnCommand(Guid Id) : ICommand<SupplierReturnDto>, ITransactionalRequest;

// <copyright file="CancelSalesReturnCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Returns;

/// <summary>
/// Cancels a return that was not received yet ("POST /api/v1/sales/returns/{id}/cancel").
/// </summary>
/// <param name="Id">The return identifier.</param>
public sealed record CancelSalesReturnCommand(Guid Id) : ICommand<SalesReturnDto>, ITransactionalRequest;

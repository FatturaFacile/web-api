// <copyright file="ReleaseSalesOrderCreditCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// The credit manager releases an order blocked by credit ("POST /api/v1/sales-orders/{id}/credit-release"): the active credit
/// holds of the order are released with the justification and the order is confirmed again. Stock allocation is not ported.
/// </summary>
/// <param name="Id">The order identifier.</param>
/// <param name="Notes">The justification of the release (5 to 2000 characters).</param>
public sealed record ReleaseSalesOrderCreditCommand(Guid Id, string? Notes) : ICommand<SalesOrderDto>, ITransactionalRequest;

// <copyright file="DeleteInvoiceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Deletes an invoice that was not issued and has no payments ("DELETE /api/v1/sales/invoices/{id}"). The number stays
/// used: the series never hands a number out twice.
/// </summary>
/// <param name="Id">The invoice identifier.</param>
public sealed record DeleteInvoiceCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;

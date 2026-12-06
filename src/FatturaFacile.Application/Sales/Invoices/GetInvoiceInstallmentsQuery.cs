// <copyright file="GetInvoiceInstallmentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Gets the payment schedule of an invoice with what each installment collected so far (Laravel "SalesReportController@installments").
/// </summary>
/// <param name="Id">The invoice identifier.</param>
public sealed record GetInvoiceInstallmentsQuery(Guid Id) : IQuery<InvoiceInstallmentsDto>;

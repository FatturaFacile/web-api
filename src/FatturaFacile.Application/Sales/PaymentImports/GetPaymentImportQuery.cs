// <copyright file="GetPaymentImportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.PaymentImports;

/// <summary>
/// Gets a bank statement import with its credits ("GET /api/v1/sales/payment-imports/{id}").
/// </summary>
/// <param name="Id">The import identifier.</param>
public sealed record GetPaymentImportQuery(Guid Id) : IQuery<PaymentImportDto>;

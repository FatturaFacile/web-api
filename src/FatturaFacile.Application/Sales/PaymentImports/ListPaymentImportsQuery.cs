// <copyright file="ListPaymentImportsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.PaymentImports;

/// <summary>
/// Lists the bank statement imports, newest first ("GET /api/v1/sales/payment-imports").
/// </summary>
/// <param name="Grid">The grid parameters.</param>
public sealed record ListPaymentImportsQuery(GridRequest Grid) : IQuery<GridResult<PaymentImportDto>>;

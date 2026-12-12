// <copyright file="OpenInstallment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.BillsPortfolio.Common;

/// <summary>An installment an effect can cover.</summary>
/// <param name="Installment">The installment.</param>
/// <param name="Invoice">Its invoice.</param>
/// <param name="OpenAmount">What is still open.</param>
public sealed record OpenInstallment(InvoiceInstallment Installment, Invoice Invoice, decimal OpenAmount);

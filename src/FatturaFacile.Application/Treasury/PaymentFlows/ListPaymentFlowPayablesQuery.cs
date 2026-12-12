// <copyright file="ListPaymentFlowPayablesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.PaymentFlows;

/// <summary>Lists the open supplier invoices of one currency that can be paid.</summary>
/// <param name="Currency">The currency, "EUR" when left out.</param>
public sealed record ListPaymentFlowPayablesQuery(string? Currency) : IQuery<IReadOnlyList<PaymentFlowPayableDto>>;

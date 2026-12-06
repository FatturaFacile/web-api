// <copyright file="GetPaymentRunQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Shows a payment run with its rows, transfers and offsets ("GET .../payment-runs/{id}").
/// </summary>
/// <param name="Id">The run.</param>
public sealed record GetPaymentRunQuery(Guid Id) : IQuery<PaymentRunDto>;

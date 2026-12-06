// <copyright file="PreviewPaymentRunQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Previews a payment run without saving it ("POST .../payment-runs/preview").
/// </summary>
/// <param name="Criteria">The body of the request.</param>
public sealed record PreviewPaymentRunQuery(PaymentRunCriteriaInput Criteria) : IQuery<PaymentRunPlanDto>;

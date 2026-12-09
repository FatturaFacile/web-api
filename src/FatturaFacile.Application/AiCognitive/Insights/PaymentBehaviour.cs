// <copyright file="PaymentBehaviour.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiCognitive.Insights;

/// <summary>
/// The payment behaviour model of a customer, as the forecasting module computes it.
/// </summary>
/// <param name="Id">The identifier of the model.</param>
/// <param name="CustomerId">The customer.</param>
/// <param name="RiskTier">The risk tier of the customer.</param>
/// <param name="Severity">The severity of the tier, from 0 (none) to 4 (worst).</param>
/// <param name="AverageDaysLate">The days the customer pays late on average.</param>
/// <param name="OnTimePaymentProbability">The probability that the customer pays on time, from 0 to 1.</param>
/// <param name="SampleSize">The invoices the model is based on.</param>
/// <param name="OpenAmount">The amount the customer still owes.</param>
public sealed record PaymentBehaviour(
    Guid Id,
    Guid CustomerId,
    string RiskTier,
    int Severity,
    decimal AverageDaysLate,
    decimal OnTimePaymentProbability,
    int SampleSize,
    decimal OpenAmount);

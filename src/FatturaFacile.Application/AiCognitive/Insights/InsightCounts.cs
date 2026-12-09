// <copyright file="InsightCounts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiCognitive.Insights;

/// <summary>
/// What a run of the predictive insights found.
/// </summary>
/// <param name="CashFlow">The cash flow alerts (0 or 1).</param>
/// <param name="LatePayment">The customers whose payment behaviour deteriorated.</param>
/// <param name="Churn">The customers whose order frequency dropped.</param>
/// <param name="Reorder">The items at or below their reorder point.</param>
/// <param name="Anomalies">The anomalies of the scan of the last 30 days; zero when the scan was not asked for.</param>
public sealed record InsightCounts(int CashFlow, int LatePayment, int Churn, int Reorder, int Anomalies);

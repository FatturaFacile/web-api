// <copyright file="PredictiveInsightsService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AiCognitive.Suggestions;
using FatturaFacile.Domain.AiCognitive;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.AiCognitive.Insights;

/// <summary>
/// Turns the statistical models and the stock rules into actionable recommendations of the review queue (Laravel
/// "PredictiveInsightsService"): a cash trough in the projection, customers whose payment behaviour deteriorated (dunning), customers
/// whose order frequency dropped (retention) and items at or below their reorder point. The numbers come from the models, not from a
/// language model, so every recommendation can be traced to its data.
/// </summary>
/// <param name="signals">The statistical signals.</param>
/// <param name="suggestions">The review queue.</param>
/// <param name="invoices">The sales invoices.</param>
/// <param name="queryExecutor">The query executor.</param>
/// <param name="clock">The clock.</param>
public sealed class PredictiveInsightsService(
    IPredictiveSignals signals,
    SuggestionService suggestions,
    IRepository<Invoice> invoices,
    IQueryExecutor queryExecutor,
    IDateTimeProvider clock)
{
    /// <summary>The severity of the payment risk tier from which a dunning recommendation is made.</summary>
    public const int MinimumRiskSeverity = 2;

    /// <summary>The severity from which a dunning recommendation is of high priority.</summary>
    public const int HighRiskSeverity = 3;

    /// <summary>The days of the recent and of the prior quarter a churn check compares.</summary>
    public const int ChurnQuarterDays = 90;

    /// <summary>The orders of the prior quarter that make a customer regular.</summary>
    public const int MinimumPriorOrders = 3;

    /// <summary>The share of the prior orders at or below which a regular customer counts as lost.</summary>
    public const decimal ChurnRatio = 0.4m;

    private const string SystemSource = "system";

    /// <summary>Generates the recommendations of the tenant.</summary>
    /// <param name="userId">The user who asked.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of recommendations of each kind; the anomalies are zero.</returns>
    public async Task<InsightCounts> GenerateAsync(Guid? userId, CancellationToken cancellationToken)
    {
        var cash = await CashFlowAsync(userId, cancellationToken).ConfigureAwait(false);
        var late = await LatePaymentAsync(userId, cancellationToken).ConfigureAwait(false);
        var churn = await ChurnAsync(userId, cancellationToken).ConfigureAwait(false);
        var reorder = await ReorderAsync(userId, cancellationToken).ConfigureAwait(false);
        return new InsightCounts(cash, late, churn, reorder, Anomalies: 0);
    }

    private static JsonArray Cite(string type, string reference) =>
        JsonSerializer.SerializeToNode(new[] { new { type, reference } })!.AsArray();

    private static string Round(decimal value, int decimals) =>
        Math.Round(value, decimals, MidpointRounding.AwayFromZero).ToString(CultureInfo.InvariantCulture);

    private async Task<int> CashFlowAsync(Guid? userId, CancellationToken cancellationToken)
    {
        if (await signals.CashFlowAsync(horizonDays: null, cancellationToken).ConfigureAwait(false) is not { } series)
        {
            return 0;
        }

        for (var index = 0; index < series.P10.Count; index++)
        {
            if (series.P10[index] >= 0m)
            {
                continue;
            }

            var date = index < series.Dates.Count ? series.Dates[index] : string.Empty;
            var payload = JsonSerializer.SerializeToNode(new
            {
                first_negative_date = date,
                p10_balance = series.P10[index],
                p50_balance_at_date = index < series.P50.Count ? series.P50[index] : 0m,
                horizon_days = series.HorizonDays,
                currency = series.Currency,
                run_id = series.RunId,
            })!.AsObject();
            _ = await suggestions.ProposeAsync(
                new SuggestionProposal(
                    SuggestionKinds.CashFlowAlert,
                    SystemSource,
                    payload,
                    0.8m,
                    "cash_flow:" + series.RunId,
                    SourceText: null,
                    FieldConfidences: null,
                    Amount: null,
                    $"In the pessimistic (10th percentile) projection the cash balance turns negative on {date}.",
                    Cite("liquidity_forecast_run", series.RunId),
                    SuggestionPriorities.High,
                    Provider: null,
                    Model: null,
                    userId),
                cancellationToken).ConfigureAwait(false);
            return 1;
        }

        return 0;
    }

    private async Task<int> LatePaymentAsync(Guid? userId, CancellationToken cancellationToken)
    {
        var count = 0;
        var models = await signals.PaymentBehavioursAsync(cancellationToken).ConfigureAwait(false);
        foreach (var model in models.Where(m => m.Severity >= MinimumRiskSeverity))
        {
            var exposure = Math.Round(model.OpenAmount, 2, MidpointRounding.AwayFromZero);
            var payload = JsonSerializer.SerializeToNode(new
            {
                customer_id = model.CustomerId,
                risk_tier = model.RiskTier,
                average_days_late = model.AverageDaysLate,
                on_time_probability = model.OnTimePaymentProbability,
                open_amount = exposure,
                recommended_action = "send_payment_reminder",
            })!.AsObject();
            var confidence = Math.Round(Math.Min(0.95m, 0.6m + (model.SampleSize * 0.02m)), 2, MidpointRounding.AwayFromZero);
            var reasoning = $"The customer pays on average {Round(model.AverageDaysLate, 1)} days late and is on time in {Round(model.OnTimePaymentProbability * 100m, 0)}% of the cases: start a reminder early.";
            _ = await suggestions.ProposeAsync(
                new SuggestionProposal(
                    SuggestionKinds.LatePaymentRisk,
                    SystemSource,
                    payload,
                    confidence,
                    "late_payment:" + model.CustomerId.ToString("D"),
                    SourceText: null,
                    FieldConfidences: null,
                    exposure,
                    reasoning,
                    Cite("customer_payment_behavior", model.Id.ToString("D")),
                    model.Severity >= HighRiskSeverity ? SuggestionPriorities.High : SuggestionPriorities.Normal,
                    Provider: null,
                    Model: null,
                    userId),
                cancellationToken).ConfigureAwait(false);
            count++;
        }

        return count;
    }

    private async Task<int> ChurnAsync(Guid? userId, CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(clock.UtcNow);
        var recentFrom = today.AddDays(-ChurnQuarterDays);
        var priorFrom = today.AddDays(-2 * ChurnQuarterDays);
        var rows = await queryExecutor
            .ToListAsync(invoices.Query().Where(i => i.Date >= priorFrom).Select(i => new { i.ContactId, i.Date, i.TotalGross }), cancellationToken)
            .ConfigureAwait(false);
        var count = 0;
        foreach (var customer in rows.GroupBy(r => r.ContactId).OrderBy(g => g.Key))
        {
            var prior = customer.Where(r => r.Date < recentFrom).ToList();
            var recent = customer.Where(r => r.Date >= recentFrom).ToList();

            // A regular customer (three or more orders in the earlier quarter) who dropped to 40% or less of that.
            if (prior.Count < MinimumPriorOrders || recent.Count > prior.Count * ChurnRatio)
            {
                continue;
            }

            var revenuePrior = Math.Round(prior.Sum(r => r.TotalGross), 2, MidpointRounding.AwayFromZero);
            var payload = JsonSerializer.SerializeToNode(new
            {
                customer_id = customer.Key,
                invoices_prior_90_days = prior.Count,
                invoices_last_90_days = recent.Count,
                revenue_prior = revenuePrior,
                revenue_recent = Math.Round(recent.Sum(r => r.TotalGross), 2, MidpointRounding.AwayFromZero),
                recommended_action = "contact_customer",
            })!.AsObject();
            var confidence = Math.Round(Math.Min(0.9m, 0.55m + ((prior.Count - recent.Count) * 0.05m)), 2, MidpointRounding.AwayFromZero);
            _ = await suggestions.ProposeAsync(
                new SuggestionProposal(
                    SuggestionKinds.ChurnRisk,
                    SystemSource,
                    payload,
                    confidence,
                    "churn:" + customer.Key.ToString("D"),
                    SourceText: null,
                    FieldConfidences: null,
                    revenuePrior,
                    $"The order frequency fell from {prior.Count} to {recent.Count} invoices in the last 90 days: contact the customer.",
                    Cite("customer", customer.Key.ToString("D")),
                    SuggestionPriorities.Normal,
                    Provider: null,
                    Model: null,
                    userId),
                cancellationToken).ConfigureAwait(false);
            count++;
        }

        return count;
    }

    private async Task<int> ReorderAsync(Guid? userId, CancellationToken cancellationToken)
    {
        var count = 0;
        var candidates = await signals.ReorderCandidatesAsync(cancellationToken).ConfigureAwait(false);
        foreach (var item in candidates.Where(c => c.Available <= c.ReorderPoint))
        {
            var payload = JsonSerializer.SerializeToNode(new
            {
                stock_item_id = item.StockItemId,
                sku = item.Sku,
                name = item.Name,
                available = item.Available,
                reorder_point = item.ReorderPoint,
                suggested_quantity = item.SuggestedQuantity,
                lead_time_days = item.LeadTimeDays,
                recommended_action = "create_purchase_requisition",
            })!.AsObject();
            _ = await suggestions.ProposeAsync(
                new SuggestionProposal(
                    SuggestionKinds.Reorder,
                    SystemSource,
                    payload,
                    0.85m,
                    "reorder:" + item.StockItemId,
                    SourceText: null,
                    FieldConfidences: null,
                    Amount: null,
                    $"Available stock {item.Available.ToString(CultureInfo.InvariantCulture)} is at or below the reorder point {item.ReorderPoint.ToString(CultureInfo.InvariantCulture)}; the supplier lead time is {item.LeadTimeDays.ToString(CultureInfo.InvariantCulture)} days.",
                    Cite("stock_item", item.StockItemId),
                    item.Available <= 0m ? SuggestionPriorities.High : SuggestionPriorities.Normal,
                    Provider: null,
                    Model: null,
                    userId),
                cancellationToken).ConfigureAwait(false);
            count++;
        }

        return count;
    }
}

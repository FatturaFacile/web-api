// <copyright file="SuggestionKinds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AiCognitive;

/// <summary>
/// The kinds of item the review queue holds (Laravel "SuggestionKind"). The first four are draft ERP entities parsed from
/// unstructured text; the others are accounting proposals, anomaly alerts and predictive recommendations.
/// </summary>
public static class SuggestionKinds
{
    /// <summary>The longest kind code.</summary>
    public const int MaxLength = 32;

    /// <summary>The longest workflow code.</summary>
    public const int WorkflowMaxLength = 40;

    /// <summary>A draft sales quote.</summary>
    public const string SalesQuote = "sales_quote";

    /// <summary>A draft purchase order.</summary>
    public const string PurchaseOrder = "purchase_order";

    /// <summary>A support ticket.</summary>
    public const string SupportTicket = "support_ticket";

    /// <summary>A contact.</summary>
    public const string Contact = "contact";

    /// <summary>An account, VAT code and cost center for a transaction.</summary>
    public const string AccountingCoding = "accounting_coding";

    /// <summary>A match between a bank transaction and an invoice.</summary>
    public const string ReconciliationMatch = "reconciliation_match";

    /// <summary>An anomaly alert.</summary>
    public const string Anomaly = "anomaly";

    /// <summary>A late payment risk.</summary>
    public const string LatePaymentRisk = "late_payment_risk";

    /// <summary>A churn risk.</summary>
    public const string ChurnRisk = "churn_risk";

    /// <summary>A reorder recommendation.</summary>
    public const string Reorder = "reorder";

    /// <summary>A cash flow alert.</summary>
    public const string CashFlowAlert = "cash_flow_alert";

    /// <summary>Gets every kind, in the order of the Laravel enum.</summary>
    public static IReadOnlyList<string> All { get; } =
    [
        SalesQuote, PurchaseOrder, SupportTicket, Contact, AccountingCoding, ReconciliationMatch, Anomaly, LatePaymentRisk, ChurnRisk, Reorder, CashFlowAlert,
    ];

    /// <summary>Gets the kinds whose approval creates an ERP record from a draft.</summary>
    public static IReadOnlyList<string> DraftEntities { get; } = [SalesQuote, PurchaseOrder, SupportTicket, Contact];

    /// <summary>Gets the automation workflows, one per kind of suggestion that exists, without repetition.</summary>
    public static IReadOnlyList<string> Workflows { get; } = [.. All.Select(WorkflowOf).Distinct(StringComparer.Ordinal)];

    /// <summary>Determines whether a value is a kind.</summary>
    /// <param name="kind">The value.</param>
    /// <returns>True for a kind.</returns>
    public static bool IsKnown(string? kind) => kind is not null && All.Contains(kind, StringComparer.Ordinal);

    /// <summary>Determines whether approving the suggestion creates an ERP record from a draft.</summary>
    /// <param name="kind">The kind.</param>
    /// <returns>True for a draft entity.</returns>
    public static bool IsDraftEntity(string? kind) => kind is not null && DraftEntities.Contains(kind, StringComparer.Ordinal);

    /// <summary>Gets the automation workflow that governs a kind of suggestion.</summary>
    /// <param name="kind">The kind.</param>
    /// <returns>The workflow code.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The kind is unknown.</exception>
    public static string WorkflowOf(string kind) => kind switch
    {
        SalesQuote or PurchaseOrder or SupportTicket or Contact => "extraction_" + kind,
        AccountingCoding => "accounting_coding",
        ReconciliationMatch => "reconciliation",
        Anomaly => "anomaly_guard",
        LatePaymentRisk or ChurnRisk or Reorder or CashFlowAlert => "predictive_insight",
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "The suggestion kind is unknown."),
    };
}

// <copyright file="ForecastFlow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.LiquidityPlanning.Common;

namespace FatturaFacile.Application.LiquidityPlanning.Forecast;

/// <summary>
/// One expected cash movement of the forecast: a date, a direction, a reliability tier (certain, probable, estimated), a category,
/// a positive amount and a label (Laravel "Flow").
/// </summary>
/// <param name="Date">The day of the movement.</param>
/// <param name="Direction">The direction: inflow or outflow.</param>
/// <param name="Tier">The reliability tier: certain, probable or estimated.</param>
/// <param name="Category">The category.</param>
/// <param name="Label">The free label (an invoice number, a contract, a name).</param>
/// <param name="Amount">The positive amount.</param>
/// <param name="LabelKey">The translation key of the label, if any.</param>
public sealed record ForecastFlow(DateOnly Date, string Direction, string Tier, string Category, string Label, decimal Amount, string? LabelKey = null)
{
    /// <summary>The inflow direction.</summary>
    public const string Inflow = "inflow";

    /// <summary>The outflow direction.</summary>
    public const string Outflow = "outflow";

    /// <summary>The certain tier.</summary>
    public const string Certain = "certain";

    /// <summary>The highly probable tier.</summary>
    public const string Probable = "probable";

    /// <summary>The estimated tier.</summary>
    public const string Estimated = "estimated";

    /// <summary>The translation key of the additional financing of a scenario.</summary>
    public const string AdditionalFinancingKey = "lpApi.category.additional_financing";

    private static readonly string[] CustomerCategories = ["receivable", "sales_order", "recurring_contract"];
    private static readonly string[] SupplierCategories = ["payable", "purchase_order"];
    private static readonly string[] DebtCategories = ["debt_principal", "debt_interest"];

    /// <summary>Gets the reliability tiers, in the order they are reported.</summary>
    public static IReadOnlyList<string> Tiers { get; } = [Certain, Probable, Estimated];

    /// <summary>Gets a value indicating whether the flow is an inflow.</summary>
    public bool IsInflow => string.Equals(Direction, Inflow, StringComparison.Ordinal);

    /// <summary>Gets a value indicating whether the flow is a collection from a customer.</summary>
    public bool IsCustomerInflow => IsInflow && CustomerCategories.Contains(Category, StringComparer.Ordinal);

    /// <summary>Gets a value indicating whether the flow is a payment to a supplier.</summary>
    public bool IsSupplierOutflow => !IsInflow && SupplierCategories.Contains(Category, StringComparer.Ordinal);

    /// <summary>Gets a value indicating whether the flow is an investment.</summary>
    public bool IsCapex => !IsInflow && string.Equals(Category, "capex", StringComparison.Ordinal);

    /// <summary>Gets a value indicating whether the flow is debt service.</summary>
    public bool IsDebtService => !IsInflow && DebtCategories.Contains(Category, StringComparer.Ordinal);

    /// <summary>Gets a value indicating whether the flow is the additional financing of a scenario.</summary>
    public bool IsFinancing => string.Equals(LabelKey, AdditionalFinancingKey, StringComparison.Ordinal);

    /// <summary>Gets the flow of a scenario's additional financing.</summary>
    /// <param name="date">The day it arrives.</param>
    /// <param name="amount">The amount.</param>
    /// <returns>The flow.</returns>
    public static ForecastFlow Financing(DateOnly date, decimal amount) =>
        new(date, Inflow, Probable, "other", "Additional financing", amount, AdditionalFinancingKey);

    /// <summary>Gets the movement of the same flow with a different amount.</summary>
    /// <param name="amount">The amount.</param>
    /// <returns>The flow.</returns>
    public ForecastFlow WithAmount(decimal amount) => this with { Amount = LiquidityFormat.Round2(amount) };
}

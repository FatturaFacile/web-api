// <copyright file="ProjectProfitabilityDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Reports;

/// <summary>Profitability of a project: revenue billed and recognised, cost by category, commitments, margin, forecast and hours.</summary>
public sealed record ProjectProfitabilityDto
{
    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the project number.</summary>
    public string ProjectNumber { get; init; } = string.Empty;

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the revenue recognition method.</summary>
    public string? RevenueRecognitionMethod { get; init; }

    /// <summary>Gets the contract value.</summary>
    public decimal ContractValue { get; init; }

    /// <summary>Gets the budget.</summary>
    public BudgetFigures Budget { get; init; } = new();

    /// <summary>Gets the revenue.</summary>
    public RevenueFigures Revenue { get; init; } = new();

    /// <summary>Gets the cost.</summary>
    public CostSection Cost { get; init; } = new();

    /// <summary>Gets the margin.</summary>
    public MarginFigures Margin { get; init; } = new();

    /// <summary>Gets the forecast.</summary>
    public ForecastFigures Forecast { get; init; } = new();

    /// <summary>Gets the hours.</summary>
    public HoursFigures Hours { get; init; } = new();

    /// <summary>The budget of the project.</summary>
    public sealed record BudgetFigures
    {
        /// <summary>Gets the status of the budget; null without one.</summary>
        public string? Status { get; init; }

        /// <summary>Gets the revenue budget.</summary>
        public decimal Revenue { get; init; }

        /// <summary>Gets the cost budget.</summary>
        public decimal Cost { get; init; }

        /// <summary>Gets the projected margin.</summary>
        public decimal Margin { get; init; }
    }

    /// <summary>The revenue of the project.</summary>
    public sealed record RevenueFigures
    {
        /// <summary>Gets the revenue invoiced.</summary>
        public decimal Billed { get; init; }

        /// <summary>Gets the invoices not issued.</summary>
        public decimal DraftBilling { get; init; }

        /// <summary>Gets the revenue recognised: the invoiced one for a project without a recognition method.</summary>
        public decimal Recognised { get; init; }

        /// <summary>Gets the hours and costs waiting for invoicing.</summary>
        public decimal UnbilledTimeAndMaterials { get; init; }

        /// <summary>Gets the contract asset.</summary>
        public decimal ContractAssetBalance { get; init; }
    }

    /// <summary>The cost of the project.</summary>
    public sealed record CostSection
    {
        /// <summary>Gets the actual cost by category.</summary>
        public IReadOnlyDictionary<string, decimal> ByCategory { get; init; } = new Dictionary<string, decimal>(StringComparer.Ordinal);

        /// <summary>Gets the actual cost.</summary>
        public decimal Actual { get; init; }

        /// <summary>Gets the open commitments.</summary>
        public decimal Committed { get; init; }

        /// <summary>Gets the cost capitalised in work in progress.</summary>
        public decimal WorkInProgress { get; init; }
    }

    /// <summary>The margin of the project.</summary>
    public sealed record MarginFigures
    {
        /// <summary>Gets the gross margin.</summary>
        public decimal GrossMargin { get; init; }

        /// <summary>Gets the gross margin percentage; null without revenue.</summary>
        public decimal? GrossMarginPercentage { get; init; }
    }

    /// <summary>The forecast of the project.</summary>
    public sealed record ForecastFigures
    {
        /// <summary>Gets the estimate at completion.</summary>
        public decimal EstimateAtCompletion { get; init; }

        /// <summary>Gets the estimate to complete.</summary>
        public decimal EstimateToComplete { get; init; }

        /// <summary>Gets the forecast revenue.</summary>
        public decimal ForecastRevenue { get; init; }

        /// <summary>Gets the forecast margin.</summary>
        public decimal ForecastMargin { get; init; }

        /// <summary>Gets the forecast margin percentage; null without revenue.</summary>
        public decimal? ForecastMarginPercentage { get; init; }

        /// <summary>Gets a value indicating whether the forecast margin is negative.</summary>
        public bool IsLossForecast { get; init; }
    }

    /// <summary>The hours of the project.</summary>
    public sealed record HoursFigures
    {
        /// <summary>Gets the approved hours.</summary>
        public decimal Approved { get; init; }

        /// <summary>Gets the approved billable hours.</summary>
        public decimal Billable { get; init; }

        /// <summary>Gets the billable ratio; null without hours.</summary>
        public decimal? BillableRatioPercentage { get; init; }
    }
}

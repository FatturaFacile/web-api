// <copyright file="ProjectForecastDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Costing;
using FatturaFacile.Application.ProjectManagement.Evm;

namespace FatturaFacile.Application.ProjectManagement.Reports;

/// <summary>Forecast to completion of a project: the earned value estimate, the remaining budget by category, the billing still to come and the outflows.</summary>
public sealed record ProjectForecastDto
{
    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the project number.</summary>
    public string ProjectNumber { get; init; } = string.Empty;

    /// <summary>Gets the earned value figures.</summary>
    public required EvmFigures Evm { get; init; }

    /// <summary>Gets the projected margin: the contract value less the estimate at completion.</summary>
    public decimal ProjectedMarginAmount { get; init; }

    /// <summary>Gets the projected margin percentage; null without a contract value.</summary>
    public decimal? ProjectedMarginPercentage { get; init; }

    /// <summary>Gets the budget against the actual cost by category.</summary>
    public required BudgetReportDto RemainingBudget { get; init; }

    /// <summary>Gets what is still to bill.</summary>
    public InflowFigures Inflows { get; init; } = new();

    /// <summary>Gets what is still to pay.</summary>
    public OutflowFigures Outflows { get; init; } = new();

    /// <summary>What is still to bill.</summary>
    public sealed record InflowFigures
    {
        /// <summary>Gets the contract value not invoiced nor drafted.</summary>
        public decimal ContractValueToBill { get; init; }

        /// <summary>Gets the invoices not issued.</summary>
        public decimal DraftInvoices { get; init; }

        /// <summary>Gets the hours and costs waiting for invoicing.</summary>
        public decimal UnbilledTimeAndMaterials { get; init; }

        /// <summary>Gets the milestones not billed.</summary>
        public IReadOnlyList<MilestoneInflow> Milestones { get; init; } = [];
    }

    /// <summary>A milestone still to bill.</summary>
    public sealed record MilestoneInflow
    {
        /// <summary>Gets the milestone.</summary>
        public Guid MilestoneId { get; init; }

        /// <summary>Gets the name.</summary>
        public string Name { get; init; } = string.Empty;

        /// <summary>Gets the date.</summary>
        public DateOnly Date { get; init; }

        /// <summary>Gets a value indicating whether the milestone is completed.</summary>
        public bool IsCompleted { get; init; }

        /// <summary>Gets the amount.</summary>
        public decimal Amount { get; init; }
    }

    /// <summary>What is still to pay.</summary>
    public sealed record OutflowFigures
    {
        /// <summary>Gets the open commitments.</summary>
        public decimal OpenCommitments { get; init; }

        /// <summary>Gets the estimate to complete.</summary>
        public decimal EstimateToComplete { get; init; }
    }
}

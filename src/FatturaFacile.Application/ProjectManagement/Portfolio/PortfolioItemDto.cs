// <copyright file="PortfolioItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Portfolio;

/// <summary>A project on the portfolio overview.</summary>
public sealed record PortfolioItemDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the number.</summary>
    public string ProjectNumber { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the health.</summary>
    public string HealthStatus { get; init; } = string.Empty;

    /// <summary>Gets the type.</summary>
    public string ProjectType { get; init; } = string.Empty;

    /// <summary>Gets the sector.</summary>
    public string SectorType { get; init; } = string.Empty;

    /// <summary>Gets the billing method.</summary>
    public string BillingMethod { get; init; } = string.Empty;

    /// <summary>Gets the customer.</summary>
    public Guid ContactId { get; init; }

    /// <summary>Gets the customer name.</summary>
    public string? CustomerName { get; init; }

    /// <summary>Gets the project manager.</summary>
    public Guid ProjectManagerUserId { get; init; }

    /// <summary>Gets the planned start.</summary>
    public DateOnly PlannedStartDate { get; init; }

    /// <summary>Gets the planned end.</summary>
    public DateOnly PlannedEndDate { get; init; }

    /// <summary>Gets the CUP code.</summary>
    public string? CupCode { get; init; }

    /// <summary>Gets the CIG code.</summary>
    public string? CigCode { get; init; }

    /// <summary>Gets the contract value.</summary>
    public decimal ContractValue { get; init; }

    /// <summary>Gets the planned hours.</summary>
    public decimal PlannedHours { get; init; }

    /// <summary>Gets the actual hours.</summary>
    public decimal ActualHours { get; init; }

    /// <summary>Gets the planned cost.</summary>
    public decimal PlannedCost { get; init; }

    /// <summary>Gets the actual cost.</summary>
    public decimal ActualCost { get; init; }

    /// <summary>Gets the planned revenue.</summary>
    public decimal PlannedRevenue { get; init; }

    /// <summary>Gets the progress.</summary>
    public decimal ProgressPercentage { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;
}

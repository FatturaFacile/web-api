// <copyright file="BudgetLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Controlling.Budgets;

/// <summary>A line of a budget plan.</summary>
public sealed record BudgetLineDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the plan.</summary>
    public Guid PlanId { get; init; }

    /// <summary>Gets the account code.</summary>
    public string? AccountCode { get; init; }

    /// <summary>Gets the nature.</summary>
    public string NatureType { get; init; } = string.Empty;

    /// <summary>Gets the cost center.</summary>
    public Guid? CostCenterId { get; init; }

    /// <summary>Gets the job.</summary>
    public Guid? JobId { get; init; }

    /// <summary>Gets the product family.</summary>
    public Guid? ProductFamilyId { get; init; }

    /// <summary>Gets the customer.</summary>
    public Guid? CustomerId { get; init; }

    /// <summary>Gets the country.</summary>
    public string? CountryCode { get; init; }

    /// <summary>Gets the region.</summary>
    public string? RegionCode { get; init; }

    /// <summary>Gets the sales agent.</summary>
    public Guid? SalesAgentId { get; init; }

    /// <summary>Gets the production department.</summary>
    public Guid? ProductionDepartmentId { get; init; }

    /// <summary>Gets January.</summary>
    [JsonPropertyName("month_01")]
    public decimal Month01 { get; init; }

    /// <summary>Gets February.</summary>
    [JsonPropertyName("month_02")]
    public decimal Month02 { get; init; }

    /// <summary>Gets March.</summary>
    [JsonPropertyName("month_03")]
    public decimal Month03 { get; init; }

    /// <summary>Gets April.</summary>
    [JsonPropertyName("month_04")]
    public decimal Month04 { get; init; }

    /// <summary>Gets May.</summary>
    [JsonPropertyName("month_05")]
    public decimal Month05 { get; init; }

    /// <summary>Gets June.</summary>
    [JsonPropertyName("month_06")]
    public decimal Month06 { get; init; }

    /// <summary>Gets July.</summary>
    [JsonPropertyName("month_07")]
    public decimal Month07 { get; init; }

    /// <summary>Gets August.</summary>
    [JsonPropertyName("month_08")]
    public decimal Month08 { get; init; }

    /// <summary>Gets September.</summary>
    [JsonPropertyName("month_09")]
    public decimal Month09 { get; init; }

    /// <summary>Gets October.</summary>
    [JsonPropertyName("month_10")]
    public decimal Month10 { get; init; }

    /// <summary>Gets November.</summary>
    [JsonPropertyName("month_11")]
    public decimal Month11 { get; init; }

    /// <summary>Gets December.</summary>
    [JsonPropertyName("month_12")]
    public decimal Month12 { get; init; }

    /// <summary>Gets the total.</summary>
    public decimal AnnualTotal { get; init; }

    /// <summary>Gets the planned quantity.</summary>
    public decimal TargetQuantity { get; init; }

    /// <summary>Gets the planned amount.</summary>
    public decimal TargetAmount { get; init; }

    /// <summary>Gets the planned margin percentage.</summary>
    public decimal? TargetMarginPercent { get; init; }

    /// <summary>Gets the distribution driver.</summary>
    public string DistributionDriver { get; init; } = string.Empty;
}

// <copyright file="AllocationContract.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Controlling.Allocations;

/// <summary>The closed lists of values of the overhead allocation.</summary>
public static class AllocationContract
{
    /// <summary>The driver that splits by the given weights.</summary>
    public const string FixedPercentageDriver = "fixed_percentage";

    /// <summary>The driver that splits by the revenue of the recipients.</summary>
    public const string RevenueShareDriver = "direct_revenue_share";

    /// <summary>The driver that splits by the direct labor hours of the recipients.</summary>
    public const string LaborHoursDriver = "direct_labor_hours";

    /// <summary>The driver that splits by the direct material and labor cost of the recipients.</summary>
    public const string CogsShareDriver = "direct_cogs_share";

    /// <summary>The recipient type of a cost center.</summary>
    public const string CostCenterRecipient = "cost_center";

    /// <summary>The recipient type of a job.</summary>
    public const string JobRecipient = "job";

    /// <summary>The status of a posted run.</summary>
    public const string Posted = "posted";

    /// <summary>The status of a reversed run.</summary>
    public const string Reversed = "reversed";

    /// <summary>The nature of the postings of a run.</summary>
    public const string PostingNature = "fixed_overhead";

    /// <summary>The reason a rule is skipped because its source has no cost to allocate.</summary>
    public const string EmptyPool = "empty_pool";

    /// <summary>The reason a rule is skipped because every recipient weighs zero.</summary>
    public const string NoDriverWeight = "no_driver_weight";

    /// <summary>The drivers of a rule.</summary>
    public static readonly IReadOnlyList<string> Drivers = [FixedPercentageDriver, RevenueShareDriver, LaborHoursDriver, CogsShareDriver, "machine_hours", "headcount", "square_meters"];

    /// <summary>The types of a recipient.</summary>
    public static readonly IReadOnlyList<string> RecipientTypes = [CostCenterRecipient, JobRecipient];

    /// <summary>The natures that make up the direct cost of a cost center.</summary>
    public static readonly IReadOnlyList<string> CostNatures = ["direct_material", "direct_labor", "variable_overhead", "fixed_overhead", "opex"];
}

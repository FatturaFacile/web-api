// <copyright file="ApportionmentRunStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticalAccounting.Runs;

/// <summary>The statuses of an apportionment run and of its steps (Laravel enum "RunStatus").</summary>
public static class ApportionmentRunStatuses
{
    /// <summary>A stored computation that writes nothing to the ledger.</summary>
    public const string Preview = "PREVIEW";

    /// <summary>A run whose allocations were posted; its period is locked.</summary>
    public const string Consolidated = "CONSOLIDATED";

    /// <summary>A consolidated run whose entries were reversed.</summary>
    public const string Reversed = "REVERSED";

    /// <summary>The status of a step that apportioned its pool.</summary>
    public const string StepExecuted = "EXECUTED";

    /// <summary>The status of a step that had nothing to apportion or nobody to apportion to.</summary>
    public const string StepSkipped = "SKIPPED";

    /// <summary>The source of the lines the consolidation posts.</summary>
    public const string SourceType = "apportionment_run";

    /// <summary>The derivation source of the lines the consolidation posts.</summary>
    public const string DerivationSource = "APPORTIONMENT";

    /// <summary>The driver type whose weights are written on the schedule step.</summary>
    public const string FixedPercentage = "FIXED_PERCENTAGE";

    /// <summary>The driver type that falls back to the revenue posted in the period.</summary>
    public const string RevenueVolume = "REVENUE_VOLUME";
}

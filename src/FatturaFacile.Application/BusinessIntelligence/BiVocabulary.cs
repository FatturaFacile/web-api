// <copyright file="BiVocabulary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>The fixed words of the business intelligence module.</summary>
public static class BiVocabulary
{
    /// <summary>Only the owner opens the record.</summary>
    public const string Private = "private";

    /// <summary>The owner and the members it is shared with open the record.</summary>
    public const string Shared = "shared";

    /// <summary>Every member of the company opens the record.</summary>
    public const string Company = "company";

    /// <summary>A dashboard.</summary>
    public const string DashboardResource = "dashboard";

    /// <summary>A saved query.</summary>
    public const string SavedQueryResource = "saved_query";

    /// <summary>The record is the caller's.</summary>
    public const string Owner = "owner";

    /// <summary>A share that only reads.</summary>
    public const string View = "view";

    /// <summary>A share that also changes.</summary>
    public const string Edit = "edit";

    /// <summary>A snapshot that could not be taken.</summary>
    public const string Failed = "failed";

    /// <summary>A snapshot or a widget that could be calculated.</summary>
    public const string Ok = "ok";

    /// <summary>A widget that could not be calculated.</summary>
    public const string Error = "error";

    /// <summary>A snapshot somebody asked for.</summary>
    public const string Manual = "manual";

    /// <summary>A snapshot the schedule took.</summary>
    public const string Scheduled = "scheduled";

    /// <summary>Gets the visibilities a user can choose; "shared" is derived from the shares.</summary>
    public static IReadOnlyList<string> SelectableVisibilities { get; } = [Private, Company];

    /// <summary>Gets the kinds of record that can be shared.</summary>
    public static IReadOnlyList<string> ResourceTypes { get; } = [DashboardResource, SavedQueryResource];

    /// <summary>Gets the permissions of a share.</summary>
    public static IReadOnlyList<string> Permissions { get; } = [View, Edit];

    /// <summary>Gets the period presets of a dashboard filter.</summary>
    public static IReadOnlyList<string> PeriodPresets { get; } =
        ["month_to_date", "last_month", "quarter_to_date", "year_to_date", "last_30_days", "last_12_months"];
}

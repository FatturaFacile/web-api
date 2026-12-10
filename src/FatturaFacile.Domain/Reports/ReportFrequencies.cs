// <copyright file="ReportFrequencies.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Reports;

/// <summary>
/// The frequencies a scheduled ERP report can be sent with (Laravel "NotificationPreference::FREQUENCIES").
/// </summary>
public static class ReportFrequencies
{
    /// <summary>Every day.</summary>
    public const string Daily = "daily";

    /// <summary>Every week.</summary>
    public const string Weekly = "weekly";

    /// <summary>Every month.</summary>
    public const string Monthly = "monthly";

    /// <summary>A custom cron expression.</summary>
    public const string CustomCron = "custom_cron";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Daily, Weekly, Monthly, CustomCron];
}

// <copyright file="TenantReportSettingValues.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Reports;

/// <summary>
/// The branding, schedule defaults and limits an administrator sets for the scheduled reports of a company.
/// </summary>
public sealed record TenantReportSettingValues
{
    /// <summary>Gets the IANA time zone the schedules follow.</summary>
    public string Timezone { get; init; } = "Europe/Zurich";

    /// <summary>Gets the default frequency of new preferences.</summary>
    public string DefaultFrequency { get; init; } = ReportFrequencies.Daily;

    /// <summary>Gets the default time of day ("HH:mm") of new preferences.</summary>
    public string DefaultSendTime { get; init; } = "07:00";

    /// <summary>Gets the sender name.</summary>
    public string? SenderName { get; init; }

    /// <summary>Gets the sender address.</summary>
    public string? SenderEmail { get; init; }

    /// <summary>Gets the logo address.</summary>
    public string? LogoUrl { get; init; }

    /// <summary>Gets the primary color ("#rrggbb").</summary>
    public string PrimaryColor { get; init; } = TenantReportSetting.DefaultPrimaryColor;

    /// <summary>Gets the secondary color ("#rrggbb").</summary>
    public string SecondaryColor { get; init; } = TenantReportSetting.DefaultSecondaryColor;

    /// <summary>Gets the HTML shown at the top of the report.</summary>
    public string? CustomHeaderHtml { get; init; }

    /// <summary>Gets the HTML shown at the bottom of the report.</summary>
    public string? CustomFooterHtml { get; init; }

    /// <summary>Gets the sections companies members can include.</summary>
    public IReadOnlyList<string> EnabledModules { get; init; } = [];

    /// <summary>Gets the reports a company may send per hour.</summary>
    public int RateLimitPerHour { get; init; } = TenantReportSetting.DefaultRateLimitPerHour;
}

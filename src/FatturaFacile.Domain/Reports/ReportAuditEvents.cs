// <copyright file="ReportAuditEvents.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Reports;

/// <summary>
/// The event types of the scheduled report audit trail.
/// </summary>
public static class ReportAuditEvents
{
    /// <summary>A user saved preferences for the first time.</summary>
    public const string PreferenceCreated = "preference_created";

    /// <summary>A user changed preferences.</summary>
    public const string PreferenceUpdated = "preference_updated";

    /// <summary>An administrator changed the company settings.</summary>
    public const string TenantSettingsUpdated = "tenant_settings_updated";

    /// <summary>A report was queued.</summary>
    public const string ReportQueued = "report_queued";

    /// <summary>A report was sent.</summary>
    public const string ReportSent = "report_sent";

    /// <summary>A report could not be sent.</summary>
    public const string ReportFailed = "report_failed";

    /// <summary>A report could not be built.</summary>
    public const string ReportGenerationFailed = "report_generation_failed";

    /// <summary>The recipient opened a report.</summary>
    public const string EmailOpened = "email_opened";

    /// <summary>The recipient followed a link of a report.</summary>
    public const string LinkClicked = "link_clicked";

    /// <summary>The recipient unsubscribed.</summary>
    public const string Unsubscribed = "unsubscribed";
}

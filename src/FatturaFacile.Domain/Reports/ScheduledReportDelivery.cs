// <copyright file="ScheduledReportDelivery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Reports;

/// <summary>
/// One scheduled ERP report mail to one recipient (table "scheduled_report_deliveries"), with its open and click tracking.
/// </summary>
/// <param name="userId">The recipient user.</param>
/// <param name="notificationPreferenceId">The preference that scheduled it, or null.</param>
/// <param name="recipientEmail">The address.</param>
/// <param name="frequency">The frequency the report was scheduled with.</param>
/// <param name="periodKey">The period of the report, or the "manual-" and "test-" key of an on-demand one.</param>
/// <param name="language">The language of the report.</param>
/// <param name="isTest">Whether it is a test report.</param>
public sealed class ScheduledReportDelivery(
    Guid userId,
    Guid? notificationPreferenceId,
    string recipientEmail,
    string frequency,
    string periodKey,
    string language,
    bool isTest) : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the recipient user.</summary>
    public Guid UserId { get; } = userId;

    /// <summary>Gets the preference that scheduled the report.</summary>
    public Guid? NotificationPreferenceId { get; } = notificationPreferenceId;

    /// <summary>Gets the recipient address.</summary>
    public string RecipientEmail { get; } = CatalogText.Required(recipientEmail, 190, nameof(recipientEmail));

    /// <summary>Gets the frequency.</summary>
    public string Frequency { get; } = CatalogText.Required(frequency, 20, nameof(frequency));

    /// <summary>Gets the period key.</summary>
    public string PeriodKey { get; } = CatalogText.Required(periodKey, 40, nameof(periodKey));

    /// <summary>Gets the language.</summary>
    public string Language { get; } = CatalogText.Required(language, 10, nameof(language));

    /// <summary>Gets a value indicating whether it is a test report.</summary>
    public bool IsTest { get; } = isTest;

    /// <summary>Gets the state, see <see cref="ReportDeliveryStatuses"/>.</summary>
    public string Status { get; private set; } = ReportDeliveryStatuses.Queued;

    /// <summary>Gets the message identifier of the mail provider.</summary>
    public string? MessageId { get; }

    /// <summary>Gets the state the mail provider reported.</summary>
    public string? ProviderStatus { get; }

    /// <summary>Gets the error of a failed delivery.</summary>
    public string? ErrorMessage { get; }

    /// <summary>Gets when it was queued.</summary>
    public DateTime QueuedAt { get; init; }

    /// <summary>Gets when it was sent.</summary>
    public DateTime? SentAt { get; }

    /// <summary>Gets when it was first opened.</summary>
    public DateTime? OpenedAt { get; private set; }

    /// <summary>Gets when a link was first followed.</summary>
    public DateTime? ClickedAt { get; private set; }

    /// <summary>Gets how many times it was opened.</summary>
    public int OpenCount { get; private set; }

    /// <summary>Gets how many links were followed.</summary>
    public int ClickCount { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Records an open: the first one stamps the time, and the state becomes "opened" unless a link was followed.</summary>
    /// <param name="at">The UTC instant.</param>
    public void RecordOpen(DateTime at)
    {
        OpenCount++;
        OpenedAt ??= at;
        if (ClickedAt is null)
        {
            Status = ReportDeliveryStatuses.Opened;
        }
    }

    /// <summary>Records a followed link: the first one stamps the time, and the state becomes "clicked".</summary>
    /// <param name="at">The UTC instant.</param>
    public void RecordClick(DateTime at)
    {
        ClickCount++;
        ClickedAt ??= at;
        Status = ReportDeliveryStatuses.Clicked;
    }
}

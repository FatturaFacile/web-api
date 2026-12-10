// <copyright file="ScheduledReportAuditLog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Reports;

/// <summary>
/// One entry of the scheduled ERP report audit trail (table "scheduled_report_audit_logs"); entries are only ever added.
/// </summary>
/// <param name="eventType">The event, see <see cref="ReportAuditEvents"/>.</param>
/// <param name="occurredAt">The UTC instant of the event.</param>
public sealed class ScheduledReportAuditLog(string eventType, DateTime occurredAt) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Longest user agent kept.</summary>
    public const int UserAgentMaxLength = 500;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the event type.</summary>
    public string EventType { get; } = CatalogText.Required(eventType, 40, nameof(eventType));

    /// <summary>Gets when the event happened.</summary>
    public DateTime OccurredAt { get; } = occurredAt;

    /// <summary>Gets the user the event concerns.</summary>
    public Guid? UserId { get; init; }

    /// <summary>Gets the delivery the event concerns.</summary>
    public Guid? DeliveryId { get; init; }

    /// <summary>Gets the address of the recipient.</summary>
    public string? RecipientEmail { get; init; }

    /// <summary>Gets the period key of the report.</summary>
    public string? PeriodKey { get; init; }

    /// <summary>Gets the message identifier of the mail provider.</summary>
    public string? MessageId { get; init; }

    /// <summary>Gets the state the mail provider reported.</summary>
    public string? ProviderStatus { get; init; }

    /// <summary>Gets the client address of the request.</summary>
    public string? IpAddress { get; init; }

    /// <summary>Gets the client software of the request.</summary>
    public string? UserAgent { get; init; }

    /// <summary>Gets the details of the event.</summary>
    public IReadOnlyDictionary<string, JsonElement>? Metadata { get; init; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}

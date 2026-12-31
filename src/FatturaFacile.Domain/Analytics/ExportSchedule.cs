// <copyright file="ExportSchedule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Analytics;

/// <summary>A recurring export of a designed report. It runs as the user who created it.</summary>
public sealed class ExportSchedule : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the company (set from the tenant context).</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the user the schedule runs as.</summary>
    public Guid UserId { get; set; }

    /// <summary>Gets or sets the report.</summary>
    public Guid DesignedReportId { get; set; }

    /// <summary>Gets or sets the name.</summary>
    public string? Name { get; set; }

    /// <summary>Gets or sets the frequency (daily, weekly, monthly or cron).</summary>
    public string Frequency { get; set; } = string.Empty;

    /// <summary>Gets or sets the weekday of a weekly schedule (1 is Monday).</summary>
    public int? DayOfWeek { get; set; }

    /// <summary>Gets or sets the day of a monthly schedule.</summary>
    public int? DayOfMonth { get; set; }

    /// <summary>Gets or sets the cron expression.</summary>
    public string? CronExpression { get; set; }

    /// <summary>Gets or sets the IANA time zone.</summary>
    public string Timezone { get; set; } = string.Empty;

    /// <summary>Gets or sets the regional locale of the file.</summary>
    public string? Locale { get; set; }

    /// <summary>Gets or sets the file format.</summary>
    public string Format { get; set; } = string.Empty;

    /// <summary>Gets or sets the delivery (email, documents or both).</summary>
    public string Delivery { get; set; } = string.Empty;

    /// <summary>Gets or sets the recipient addresses of a dated schedule, as JSON.</summary>
    public string RecipientsJson { get; set; } = "[]";

    /// <summary>Gets or sets the internal recipients, as JSON.</summary>
    public string RecipientUserIdsJson { get; set; } = "[]";

    /// <summary>Gets or sets the external recipients, as JSON.</summary>
    public string ExternalEmailsJson { get; set; } = "[]";

    /// <summary>Gets or sets the delivery channels, as JSON.</summary>
    public string ChannelsJson { get; set; } = "{}";

    /// <summary>Gets or sets the protected SFTP settings.</summary>
    public string? SftpProtected { get; set; }

    /// <summary>Gets or sets the protected webhook signing secret.</summary>
    public string? WebhookSecretProtected { get; set; }

    /// <summary>Gets or sets a value indicating whether the schedule runs by itself.</summary>
    public bool IsActive { get; set; }

    /// <summary>Gets or sets the local date of the next run.</summary>
    public DateOnly? NextRunOn { get; set; }

    /// <summary>Gets or sets the UTC instant of the next run.</summary>
    public DateTime? NextRunAt { get; set; }

    /// <summary>Gets or sets the UTC instant of the last run.</summary>
    public DateTime? LastRunAt { get; set; }

    /// <summary>Gets or sets the outcome of the last run (ok or failed).</summary>
    public string? LastStatus { get; set; }

    /// <summary>Gets or sets the error of the last run.</summary>
    public string? LastError { get; set; }

    /// <summary>Sets the company.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}

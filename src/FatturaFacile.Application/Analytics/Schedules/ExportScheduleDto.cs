// <copyright file="ExportScheduleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics.Schedules;

/// <summary>An export schedule.</summary>
public sealed record ExportScheduleDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the user the schedule runs as.</summary>
    public Guid UserId { get; init; }

    /// <summary>Gets the report.</summary>
    public Guid DesignedReportId { get; init; }

    /// <summary>Gets the name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the frequency.</summary>
    public string Frequency { get; init; } = string.Empty;

    /// <summary>Gets the weekday.</summary>
    public int? DayOfWeek { get; init; }

    /// <summary>Gets the day of the month.</summary>
    public int? DayOfMonth { get; init; }

    /// <summary>Gets the cron expression.</summary>
    public string? CronExpression { get; init; }

    /// <summary>Gets the time zone.</summary>
    public string Timezone { get; init; } = string.Empty;

    /// <summary>Gets the locale.</summary>
    public string? Locale { get; init; }

    /// <summary>Gets the format.</summary>
    public string Format { get; init; } = string.Empty;

    /// <summary>Gets the delivery.</summary>
    public string Delivery { get; init; } = string.Empty;

    /// <summary>Gets the addresses of a dated schedule.</summary>
    public IReadOnlyList<string> Recipients { get; init; } = [];

    /// <summary>Gets the internal recipients.</summary>
    public IReadOnlyList<Guid> RecipientUserIds { get; init; } = [];

    /// <summary>Gets the external recipients.</summary>
    public IReadOnlyList<string> ExternalEmails { get; init; } = [];

    /// <summary>Gets the channels.</summary>
    public ScheduleChannelsDto DeliveryChannels { get; init; } = new(Email: false, [], DmsFolderId: null, WebhookUrl: null);

    /// <summary>Gets the SFTP settings.</summary>
    public ScheduleSftpDto? Sftp { get; init; }

    /// <summary>Gets a value indicating whether a webhook signing secret is stored.</summary>
    public bool WebhookSecretSet { get; init; }

    /// <summary>Gets a value indicating whether the schedule is active.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets the date of the next run.</summary>
    public DateOnly? NextRunOn { get; init; }

    /// <summary>Gets the instant of the next run.</summary>
    public DateTimeOffset? NextRunAt { get; init; }

    /// <summary>Gets the instant of the last run.</summary>
    public DateTimeOffset? LastRunAt { get; init; }

    /// <summary>Gets the outcome of the last run.</summary>
    public string? LastStatus { get; init; }

    /// <summary>Gets the error of the last run.</summary>
    public string? LastError { get; init; }
}

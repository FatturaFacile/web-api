// <copyright file="ExportScheduleInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics.Schedules;

/// <summary>A request to save a schedule: dated (frequency and delivery) or cron (expression and channels).</summary>
public sealed record ExportScheduleInput
{
    /// <summary>Gets the report.</summary>
    public string? DesignedReportId { get; init; }

    /// <summary>Gets the name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the frequency of a dated schedule.</summary>
    public string? Frequency { get; init; }

    /// <summary>Gets the weekday (1 is Monday).</summary>
    public int? DayOfWeek { get; init; }

    /// <summary>Gets the day of the month.</summary>
    public int? DayOfMonth { get; init; }

    /// <summary>Gets the cron expression.</summary>
    public string? CronExpression { get; init; }

    /// <summary>Gets the time zone.</summary>
    public string? Timezone { get; init; }

    /// <summary>Gets the locale.</summary>
    public string? Locale { get; init; }

    /// <summary>Gets the format.</summary>
    public string? Format { get; init; }

    /// <summary>Gets the delivery of a dated schedule.</summary>
    public string? Delivery { get; init; }

    /// <summary>Gets the addresses of a dated schedule.</summary>
    public IReadOnlyList<string>? Recipients { get; init; }

    /// <summary>Gets the internal recipients of a cron schedule.</summary>
    public IReadOnlyList<string>? RecipientUserIds { get; init; }

    /// <summary>Gets the external recipients of a cron schedule.</summary>
    public IReadOnlyList<string>? ExternalEmails { get; init; }

    /// <summary>Gets the channels of a cron schedule.</summary>
    public ScheduleChannelsInput? Channels { get; init; }

    /// <summary>Gets the SFTP settings.</summary>
    public ScheduleSftpInput? Sftp { get; init; }

    /// <summary>Gets a value indicating whether the request mentions SFTP (otherwise the stored settings are kept).</summary>
    public bool SftpProvided { get; init; }

    /// <summary>Gets whether the schedule is active.</summary>
    public bool? IsActive { get; init; }

    /// <summary>Gets a value indicating whether this is a cron schedule.</summary>
    public bool IsCron => !string.IsNullOrWhiteSpace(CronExpression);
}

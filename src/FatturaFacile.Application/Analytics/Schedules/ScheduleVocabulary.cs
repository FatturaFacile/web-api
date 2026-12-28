// <copyright file="ScheduleVocabulary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics.Schedules;

/// <summary>The words of the export schedules and runs.</summary>
public static class ScheduleVocabulary
{
    /// <summary>Every day.</summary>
    public const string Daily = "daily";

    /// <summary>Every week.</summary>
    public const string Weekly = "weekly";

    /// <summary>Every month.</summary>
    public const string Monthly = "monthly";

    /// <summary>A cron expression.</summary>
    public const string Cron = "cron";

    /// <summary>Delivery by e-mail.</summary>
    public const string Email = "email";

    /// <summary>Delivery to the documents module.</summary>
    public const string Documents = "documents";

    /// <summary>E-mail and documents.</summary>
    public const string Both = "both";

    /// <summary>A run in progress.</summary>
    public const string Running = "running";

    /// <summary>A run that finished.</summary>
    public const string Completed = "completed";

    /// <summary>A run that failed.</summary>
    public const string Failed = "failed";

    /// <summary>The last status of a schedule that ran well.</summary>
    public const string Ok = "ok";

    /// <summary>The time zone used when none is given.</summary>
    public const string DefaultTimezone = "Europe/Zurich";

    /// <summary>Gets the frequencies of a dated schedule.</summary>
    public static IReadOnlyList<string> DatedFrequencies { get; } = [Daily, Weekly, Monthly];

    /// <summary>Gets the deliveries.</summary>
    public static IReadOnlyList<string> Deliveries { get; } = [Email, Documents, Both];
}

// <copyright file="PrjTimesheetVocabulary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ProjectManagement;

/// <summary>The codes of timesheets.</summary>
public static class PrjTimesheetVocabulary
{
    /// <summary>A week not yet submitted.</summary>
    public const string Draft = "Draft";

    /// <summary>A week waiting for approval.</summary>
    public const string Submitted = "Submitted";

    /// <summary>An approved week or decision.</summary>
    public const string Approved = "Approved";

    /// <summary>A week or decision sent back.</summary>
    public const string Rejected = "Rejected";

    /// <summary>A closed week.</summary>
    public const string Locked = "Locked";

    /// <summary>An entry being written.</summary>
    public const string EntryDraft = "draft";

    /// <summary>An entry waiting for approval.</summary>
    public const string EntrySubmitted = "submitted";

    /// <summary>An approved entry.</summary>
    public const string EntryApproved = "approved";

    /// <summary>An entry sent back.</summary>
    public const string EntryRejected = "rejected";

    /// <summary>No decision of the project manager yet.</summary>
    public const string Pending = "Pending";

    /// <summary>Not ready for invoicing.</summary>
    public const string Unbilled = "Unbilled";

    /// <summary>Waiting for invoicing.</summary>
    public const string ReadyToBill = "ReadyToBill";

    /// <summary>Invoiced.</summary>
    public const string Billed = "Billed";

    /// <summary>The activity of rows that name none.</summary>
    public const string DefaultActivity = "GENERAL";

    /// <summary>Gets the activity types of a timesheet row.</summary>
    public static IReadOnlyList<string> ActivityTypes { get; } =
        ["DEVELOPMENT", "DESIGN", "ANALYSIS", "TESTING", "MEETING", "SUPPORT", "MANAGEMENT", "TRAVEL", "TRAINING", "ADMINISTRATION", DefaultActivity];

    /// <summary>Tells whether a week or an entry can still be changed.</summary>
    /// <param name="status">The status of the week or of the entry.</param>
    /// <returns>Whether it is a draft or was sent back.</returns>
    public static bool IsEditable(string status) =>
        string.Equals(status, Draft, StringComparison.OrdinalIgnoreCase) || string.Equals(status, Rejected, StringComparison.OrdinalIgnoreCase);
}

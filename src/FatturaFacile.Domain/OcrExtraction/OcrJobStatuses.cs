// <copyright file="OcrJobStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.OcrExtraction;

/// <summary>The states of an extraction job.</summary>
public static class OcrJobStatuses
{
    /// <summary>The job waits for the engine.</summary>
    public const string Queued = "queued";

    /// <summary>The engine is reading the document.</summary>
    public const string Processing = "processing";

    /// <summary>The engine proposed the fields and a person has to review them.</summary>
    public const string ReadyForReview = "ready_for_review";

    /// <summary>A person confirmed the reviewed document.</summary>
    public const string Confirmed = "confirmed";

    /// <summary>A person rejected the document.</summary>
    public const string Rejected = "rejected";

    /// <summary>No engine could read the document; a person can still enter the fields.</summary>
    public const string Failed = "failed";

    /// <summary>Gets every state.</summary>
    public static IReadOnlyList<string> All { get; } = [Queued, Processing, ReadyForReview, Confirmed, Rejected, Failed];

    /// <summary>Gets the states of the jobs that still wait for a person: the review inbox.</summary>
    public static IReadOnlyList<string> Inbox { get; } = [Queued, Processing, ReadyForReview, Failed];

    /// <summary>Gets the states in which the reviewed fields can still be edited, saved as a draft or confirmed.</summary>
    public static IReadOnlyList<string> Reviewable { get; } = [ReadyForReview, Failed];

    /// <summary>Tells whether a state is final: a confirmed or a rejected job is never changed again.</summary>
    /// <param name="status">The state.</param>
    /// <returns>True for a confirmed or a rejected job.</returns>
    public static bool IsFinal(string status) =>
        string.Equals(status, Confirmed, StringComparison.Ordinal) || string.Equals(status, Rejected, StringComparison.Ordinal);
}

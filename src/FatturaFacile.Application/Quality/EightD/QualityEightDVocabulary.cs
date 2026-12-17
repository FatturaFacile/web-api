// <copyright file="QualityEightDVocabulary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.QualityMaintenance;

namespace FatturaFacile.Application.Quality.EightD;

/// <summary>The words of the quality module for the 8D reports of quality maintenance.</summary>
public static class QualityEightDVocabulary
{
    /// <summary>The closed status.</summary>
    public const string Closed = "closed";

    /// <summary>The completed task status.</summary>
    public const string Completed = "completed";

    /// <summary>The containment kind.</summary>
    public const string Containment = "containment";

    /// <summary>The done status quality maintenance gives a task.</summary>
    public const string Done = "done";

    /// <summary>The outcome of a verification that succeeded.</summary>
    public const string Effective = "effective";

    /// <summary>The outcome of a verification that failed.</summary>
    public const string NotEffective = "not_effective";

    /// <summary>Gets the task kinds.</summary>
    public static IReadOnlyList<string> Kinds { get; } = [Containment, QualityVocabulary.Corrective, QualityVocabulary.Preventive];

    /// <summary>Gets the statuses a task can be given.</summary>
    public static IReadOnlyList<string> ActionStatuses { get; } = [QmcVocabulary.Open, QmcVocabulary.InProgress, Completed, QmcVocabulary.Cancelled];

    /// <summary>Gets the verification outcomes.</summary>
    public static IReadOnlyList<string> Outcomes { get; } = [Effective, NotEffective];

    /// <summary>Gets the stored statuses a closed report has.</summary>
    public static IReadOnlyList<string> ClosedStatuses { get; } = [QualityVocabulary.Completed, QualityVocabulary.Verified];

    /// <summary>Gets the discipline a kind of task belongs to.</summary>
    /// <param name="kind">The kind.</param>
    /// <returns>The discipline number.</returns>
    public static int DisciplineOf(string kind) => kind switch
    {
        Containment => 3,
        QualityVocabulary.Corrective => 5,
        _ => 7,
    };

    /// <summary>Gets the status of the quality module of a stored report status.</summary>
    /// <param name="status">The stored status.</param>
    /// <returns>The status shown.</returns>
    public static string StatusOf(string status) => ClosedStatuses.Contains(status, StringComparer.Ordinal) ? Closed : status;
}

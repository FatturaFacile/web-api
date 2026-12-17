// <copyright file="ChangeOrderVocabulary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Plm;

/// <summary>The values and workflow of engineering change orders.</summary>
public static class ChangeOrderVocabulary
{
    /// <summary>The status of an editable order.</summary>
    public const string Draft = "draft";

    /// <summary>The status of an order waiting for approvals.</summary>
    public const string InReview = "in_review";

    /// <summary>The status of an approved order.</summary>
    public const string Approved = "approved";

    /// <summary>The status of a rejected order.</summary>
    public const string Rejected = "rejected";

    /// <summary>The status of an implemented order.</summary>
    public const string Implemented = "implemented";

    /// <summary>The status of a cancelled order.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>The stage of a draft.</summary>
    public const string StageDraft = "Draft";

    /// <summary>The stage of a submitted request.</summary>
    public const string StageSubmitted = "EcrSubmitted";

    /// <summary>The stage of a request being evaluated.</summary>
    public const string StageEvaluation = "UnderEvaluation";

    /// <summary>The stage of an approved order.</summary>
    public const string StageApproved = "EcoApproved";

    /// <summary>The stage of a released notice.</summary>
    public const string StageReleased = "EcnReleased";

    /// <summary>The stage of a closed notice.</summary>
    public const string StageClosed = "Closed";

    /// <summary>The stage of a rejected order.</summary>
    public const string StageRejected = "Rejected";

    /// <summary>The stage of a cancelled order.</summary>
    public const string StageCancelled = "Cancelled";

    /// <summary>The status of an approval step without a decision.</summary>
    public const string StepPending = "pending";

    /// <summary>The status of an approved step.</summary>
    public const string StepApproved = "approved";

    /// <summary>The status of a rejected step.</summary>
    public const string StepRejected = "rejected";

    /// <summary>The disposition that consumes the stock first.</summary>
    public const string UseUpStock = "UseUp_EsaurimentoScorte";

    /// <summary>The disposition that reworks the stock.</summary>
    public const string ReworkInHouse = "ReworkInHouse";

    /// <summary>The disposition that blocks the stock at once.</summary>
    public const string ScrapImmediately = "ScrapImmediately";

    /// <summary>The reason that forces an immediate cutover.</summary>
    public const string SafetyFix = "QualitySafetyFix";

    /// <summary>The default reason.</summary>
    public const string CostReduction = "CostReduction";

    /// <summary>Gets the statuses.</summary>
    public static IReadOnlyList<string> Statuses { get; } = [Draft, InReview, Approved, Rejected, Implemented, Cancelled];

    /// <summary>Gets the change types.</summary>
    public static IReadOnlyList<string> ChangeTypes { get; } = ["design", "material", "process", "documentation"];

    /// <summary>Gets the priorities.</summary>
    public static IReadOnlyList<string> Priorities { get; } = ["low", "normal", "high", "critical"];

    /// <summary>Gets the status that a workflow stage belongs to.</summary>
    /// <param name="stage">The stage.</param>
    /// <returns>The status.</returns>
    public static string StatusOf(string stage) => stage switch
    {
        StageSubmitted or StageEvaluation => InReview,
        StageApproved => Approved,
        StageReleased or StageClosed => Implemented,
        StageRejected => Rejected,
        StageCancelled => Cancelled,
        _ => Draft,
    };

    /// <summary>Says whether the workflow can move from one stage to another.</summary>
    /// <param name="from">The current stage.</param>
    /// <param name="to">The requested stage.</param>
    /// <returns>True when the move is allowed.</returns>
    public static bool CanAdvance(string from, string to) =>
        string.Equals(from, to, StringComparison.Ordinal) || (from, to) switch
        {
            (StageDraft, StageSubmitted or StageCancelled) => true,
            (StageSubmitted, StageEvaluation or StageApproved or StageRejected or StageCancelled) => true,
            (StageEvaluation, StageApproved or StageRejected or StageCancelled) => true,
            (StageApproved, StageReleased or StageCancelled) => true,
            (StageReleased, StageClosed) => true,
            _ => false,
        };
}

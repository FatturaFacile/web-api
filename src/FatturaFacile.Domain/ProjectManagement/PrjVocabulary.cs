// <copyright file="PrjVocabulary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ProjectManagement;

/// <summary>The values of the projects module, as stored and exchanged.</summary>
public static class PrjVocabulary
{
    /// <summary>A project not yet planned.</summary>
    public const string Draft = "draft";

    /// <summary>A planned project.</summary>
    public const string Planned = "planned";

    /// <summary>An approved project.</summary>
    public const string Approved = "approved";

    /// <summary>A running project.</summary>
    public const string Active = "active";

    /// <summary>A paused project.</summary>
    public const string OnHold = "on_hold";

    /// <summary>A project whose work is done.</summary>
    public const string Completed = "completed";

    /// <summary>A cancelled project.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>A closed project.</summary>
    public const string Closed = "closed";

    /// <summary>Revenue recognised by the percentage of completion.</summary>
    public const string RecognitionPercentage = "percentage_of_completion";

    /// <summary>Revenue recognised when the contract is completed.</summary>
    public const string RecognitionCompleted = "completed_contract";

    /// <summary>The status of a new task.</summary>
    public const string TaskBacklog = "backlog";

    /// <summary>A task being worked on.</summary>
    public const string TaskInProgress = "in_progress";

    /// <summary>A finished task.</summary>
    public const string TaskCompleted = "completed";

    /// <summary>The status of a phase not started.</summary>
    public const string PhasePending = "pending";

    /// <summary>The WBS node without duration.</summary>
    public const string WbsMilestone = "milestone";

    /// <summary>The WBS status of finished work.</summary>
    public const string WbsDone = "done";

    /// <summary>Gets the types of link between tasks; the first is the default.</summary>
    public static IReadOnlyList<string> TaskDependencyTypes { get; } = ["finish_to_start", "start_to_start", "finish_to_finish", "start_to_finish"];

    /// <summary>Gets the kinds of WBS node.</summary>
    public static IReadOnlyList<string> WbsNodeTypes { get; } = ["phase", "deliverable", "work_package", WbsMilestone];

    /// <summary>Gets the statuses of a WBS node.</summary>
    public static IReadOnlyList<string> WbsStatuses { get; } = [TaskBacklog, "todo", TaskInProgress, "review", WbsDone, "blocked"];

    /// <summary>Gets the statuses in which the project no longer accepts changes.</summary>
    public static IReadOnlyList<string> FinalStatuses { get; } = [Closed, Cancelled];

    /// <summary>Gets the statuses the status endpoint can set.</summary>
    public static IReadOnlyList<string> StatusTargets { get; } = [Planned, Active, OnHold, Completed, Cancelled];

    /// <summary>Gets the project types.</summary>
    public static IReadOnlyList<string> ProjectTypes { get; } =
        ["fixed_price", "time_and_material", "time_and_materials", "milestone", "internal_rd", "construction", "consulting", "software_dev", "internal", "customer", "maintenance", "capex"];

    /// <summary>Gets the billing methods.</summary>
    public static IReadOnlyList<string> BillingMethods { get; } =
        ["fixed_price", "time_and_materials", "time_material", "cost_plus", "internal", "milestone_based", "percentage_of_completion", "milestone"];

    /// <summary>Gets the revenue recognition methods.</summary>
    public static IReadOnlyList<string> RecognitionMethods { get; } = [RecognitionPercentage, RecognitionCompleted];

    /// <summary>Gets the industries a project belongs to.</summary>
    public static IReadOnlyList<string> SectorTypes { get; } = ["epc", "software", "professional_firm", "shipbuilding_construction", "general"];

    /// <summary>Gets the FatturaPA blocks that can carry the CUP and CIG codes.</summary>
    public static IReadOnlyList<string> SdiReferenceBlocks { get; } = ["contract", "convention"];

    /// <summary>Gets the task statuses.</summary>
    public static IReadOnlyList<string> TaskStatuses { get; } = [TaskBacklog, "todo", TaskInProgress, "review", TaskCompleted, "blocked"];

    /// <summary>Gets the task priorities.</summary>
    public static IReadOnlyList<string> Priorities { get; } = ["low", "medium", "high", "urgent"];
}

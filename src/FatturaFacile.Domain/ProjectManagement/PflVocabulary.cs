// <copyright file="PflVocabulary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ProjectManagement;

/// <summary>The stored values of the project portfolio.</summary>
public static class PflVocabulary
{
    /// <summary>The value "ClientBillable".</summary>
    public const string ClientBillable = "ClientBillable";

    /// <summary>The value "InternalRAndD".</summary>
    public const string InternalRAndD = "InternalRAndD";

    /// <summary>The value "CapexInvestment".</summary>
    public const string CapexInvestment = "CapexInvestment";

    /// <summary>The value "TimeAndMaterials".</summary>
    public const string TimeAndMaterials = "TimeAndMaterials";

    /// <summary>The value "FixedPrice".</summary>
    public const string FixedPrice = "FixedPrice";

    /// <summary>The value "SalProgress".</summary>
    public const string SalProgress = "SalProgress";

    /// <summary>The value "Retainer".</summary>
    public const string Retainer = "Retainer";

    /// <summary>The value "Planning".</summary>
    public const string Planning = "Planning";

    /// <summary>The value "Active".</summary>
    public const string Active = "Active";

    /// <summary>The value "OnHold".</summary>
    public const string OnHold = "OnHold";

    /// <summary>The value "Completed".</summary>
    public const string Completed = "Completed";

    /// <summary>The value "Cancelled".</summary>
    public const string Cancelled = "Cancelled";

    /// <summary>The value "DatiContratto".</summary>
    public const string DatiContratto = "DatiContratto";

    /// <summary>The value "DatiConvenzione".</summary>
    public const string DatiConvenzione = "DatiConvenzione";

    /// <summary>The value "Phase".</summary>
    public const string Phase = "Phase";

    /// <summary>The value "Deliverable".</summary>
    public const string Deliverable = "Deliverable";

    /// <summary>The value "WorkPackage".</summary>
    public const string WorkPackage = "WorkPackage";

    /// <summary>The value "Milestone".</summary>
    public const string Milestone = "Milestone";

    /// <summary>The open column of the board.</summary>
    public const string Todo = "todo";

    /// <summary>The value "in_progress".</summary>
    public const string InProgress = "in_progress";

    /// <summary>The value "review".</summary>
    public const string Review = "review";

    /// <summary>The value "done".</summary>
    public const string Done = "done";

    /// <summary>The value "FS".</summary>
    public const string FinishToStart = "FS";

    /// <summary>The value "SS".</summary>
    public const string StartToStart = "SS";

    /// <summary>The value "FF".</summary>
    public const string FinishToFinish = "FF";

    /// <summary>The value "SF".</summary>
    public const string StartToFinish = "SF";

    /// <summary>Gets the WBS node types.</summary>
    public static IReadOnlyList<string> NodeTypes { get; } = [Phase, Deliverable, WorkPackage, Milestone];

    /// <summary>Gets the Kanban columns.</summary>
    public static IReadOnlyList<string> KanbanStatuses { get; } = [Todo, InProgress, Review, Done];

    /// <summary>Gets the link types.</summary>
    public static IReadOnlyList<string> DependencyTypes { get; } = [FinishToStart, StartToStart, FinishToFinish, StartToFinish];

    /// <summary>Gets the project types.</summary>
    public static IReadOnlyList<string> ProjectTypes { get; } = [ClientBillable, InternalRAndD, CapexInvestment];

    /// <summary>Gets the billing models.</summary>
    public static IReadOnlyList<string> BillingModels { get; } = [TimeAndMaterials, FixedPrice, SalProgress, Retainer];

    /// <summary>Gets the project statuses.</summary>
    public static IReadOnlyList<string> ProjectStatuses { get; } = [Planning, Active, OnHold, Completed, Cancelled];

    /// <summary>Gets the FatturaPA reference blocks.</summary>
    public static IReadOnlyList<string> PaDocumentTypes { get; } = [DatiContratto, DatiConvenzione];
}

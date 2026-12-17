// <copyright file="PlmVocabulary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Plm;

/// <summary>The values of product lifecycle management (Laravel module "62_Plm").</summary>
public static class PlmVocabulary
{
    /// <summary>The status of an editable revision.</summary>
    public const string Draft = "draft";

    /// <summary>The status of a released revision.</summary>
    public const string Released = "released";

    /// <summary>The status of a retired revision.</summary>
    public const string Obsolete = "obsolete";

    /// <summary>The lifecycle state of a prototype.</summary>
    public const string InDesignPrototype = "InDesign_Prototype";

    /// <summary>The lifecycle state of a revision under review.</summary>
    public const string UnderReview = "UnderReview";

    /// <summary>The lifecycle state of the revision in production.</summary>
    public const string ReleasedForProduction = "ReleasedForProduction";

    /// <summary>The lifecycle state of a revision used up with the remaining stock.</summary>
    public const string PhaseOutUseUpStock = "PhaseOut_UseUpStock";

    /// <summary>The lifecycle state of a blocked revision.</summary>
    public const string ObsoleteBlocked = "ObsoleteBlocked";

    /// <summary>The status of a document waiting for a decision.</summary>
    public const string DocumentInReview = "in_review";

    /// <summary>The status of an approved document.</summary>
    public const string DocumentApproved = "approved";

    /// <summary>The status of a CAD import that has not reached the manufacturing bill.</summary>
    public const string CadParsed = "Parsed";

    /// <summary>The status of a CAD import written to the manufacturing bill.</summary>
    public const string CadCommitted = "Committed";

    /// <summary>Gets the extensions that a browser may show inline.</summary>
    public static IReadOnlyList<string> PreviewableExtensions { get; } = ["pdf", "png", "jpg", "jpeg", "svg"];

    /// <summary>Gets the revision statuses.</summary>
    public static IReadOnlyList<string> RevisionStatuses { get; } = [Draft, Released, Obsolete];

    /// <summary>Gets the lifecycle states.</summary>
    public static IReadOnlyList<string> LifecycleStates { get; } = [InDesignPrototype, UnderReview, ReleasedForProduction, PhaseOutUseUpStock, ObsoleteBlocked];

    /// <summary>Gets the change order workflow stages.</summary>
    public static IReadOnlyList<string> WorkflowStages { get; } = ["Draft", "EcrSubmitted", "UnderEvaluation", "EcoApproved", "EcnReleased", "Closed", "Rejected", "Cancelled"];

    /// <summary>Gets the change reasons.</summary>
    public static IReadOnlyList<string> ChangeReasons { get; } = ["CostReduction", "QualitySafetyFix", "ComponentObsolescence", "CustomerRequest", "RegulatoryCompliance", "ManufacturingOptimization"];

    /// <summary>Gets the rules for the existing stock.</summary>
    public static IReadOnlyList<string> StockDispositionRules { get; } = ["UseUp_EsaurimentoScorte", "ReworkInHouse", "ScrapImmediately"];

    /// <summary>Gets the departments that sign off a change.</summary>
    public static IReadOnlyList<string> ApprovalDepartments { get; } = ["Engineering", "Quality", "Purchasing", "Production"];

    /// <summary>Gets the CAD systems.</summary>
    public static IReadOnlyList<string> CadSourceSystems { get; } = ["SolidWorks", "Inventor", "Creo", "NX", "Eplan", "Altium", "GenericXmlCsvStep"];

    /// <summary>Gets the technical document categories.</summary>
    public static IReadOnlyList<string> DocumentCategories { get; } = ["drawing", "cad_model", "datasheet", "certificate", "work_instruction", "specification", "test_report", "other"];

    /// <summary>Gets the technical document statuses.</summary>
    public static IReadOnlyList<string> DocumentStatuses { get; } = [Draft, DocumentInReview, DocumentApproved, Obsolete];

    /// <summary>Gets the accepted technical document extensions.</summary>
    public static IReadOnlyList<string> DocumentExtensions { get; } =
        ["pdf", "dwg", "dxf", "step", "stp", "stl", "iges", "igs", "png", "jpg", "jpeg", "svg", "tif", "tiff", "doc", "docx", "xls", "xlsx", "txt", "csv", "zip"];

    /// <summary>Gets the status that a lifecycle state belongs to.</summary>
    /// <param name="lifecycleState">The lifecycle state.</param>
    /// <returns>The status.</returns>
    public static string StatusOf(string lifecycleState) => lifecycleState switch
    {
        ReleasedForProduction or PhaseOutUseUpStock => Released,
        ObsoleteBlocked => Obsolete,
        _ => Draft,
    };

    /// <summary>
    /// Says whether a revision can be moved by hand from one state to another. Releasing for production is not a manual
    /// move: it happens through the release of the first revision or through a change order.
    /// </summary>
    /// <param name="from">The current state.</param>
    /// <param name="to">The requested state.</param>
    /// <returns>True when the move is allowed.</returns>
    public static bool CanTransition(string from, string to) =>
        string.Equals(from, to, StringComparison.Ordinal) || (from, to) switch
        {
            (InDesignPrototype, UnderReview) or (UnderReview, InDesignPrototype) => true,
            (ReleasedForProduction, PhaseOutUseUpStock or ObsoleteBlocked) => true,
            (PhaseOutUseUpStock, ObsoleteBlocked) => true,
            _ => false,
        };
}

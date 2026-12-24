// <copyright file="CustomsWorkflowStages.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Customs;

/// <summary>
/// The customs file of a shipment as the trader follows it, derived from the declaration status and the assessment
/// decision (eVV): draft, declared, cleared, archived_evv.
/// </summary>
public static class CustomsWorkflowStages
{
    /// <summary>Not yet at customs.</summary>
    public const string Draft = "draft";

    /// <summary>At customs.</summary>
    public const string Declared = "declared";

    /// <summary>Accepted.</summary>
    public const string Cleared = "cleared";

    /// <summary>Accepted and its assessment decision archived.</summary>
    public const string ArchivedEvv = "archived_evv";

    /// <summary>Derives the stage; a cancelled declaration is outside the flow.</summary>
    /// <param name="status">The declaration status.</param>
    /// <param name="hasAssessmentDecision">Whether the assessment decision is archived.</param>
    /// <returns>The stage, or <see langword="null"/> when cancelled.</returns>
    public static string? Resolve(string status, bool hasAssessmentDecision) => status switch
    {
        CustomsDeclarationStatuses.Cancelled => null,
        CustomsDeclarationStatuses.Submitted => Declared,
        CustomsDeclarationStatuses.Accepted => hasAssessmentDecision ? ArchivedEvv : Cleared,
        _ => Draft,
    };
}

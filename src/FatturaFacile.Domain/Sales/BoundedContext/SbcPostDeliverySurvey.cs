// <copyright file="SbcPostDeliverySurvey.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales.BoundedContext;

/// <summary>
/// A post-delivery survey of the sales bounded context (table "sbc_post_delivery_surveys").
/// </summary>
public sealed class SbcPostDeliverySurvey : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the dossier identifier.
    /// </summary>
    public Guid? DossierId { get; init; }

    /// <summary>
    /// Gets the DDT invoice identifier.
    /// </summary>
    public Guid? DdtInvoiceId { get; init; }

    /// <summary>
    /// Gets the survey code.
    /// </summary>
    public string SurveyCode { get; init; } = string.Empty;

    /// <summary>
    /// Gets the trigger event.
    /// </summary>
    public string TriggerEvent { get; init; } = string.Empty;

    /// <summary>
    /// Gets the NPS score.
    /// </summary>
    public int NpsScore { get; init; }

    /// <summary>
    /// Gets the CSAT score.
    /// </summary>
    public int CsatScore { get; init; }

    /// <summary>
    /// Gets the CES score.
    /// </summary>
    public int CesScore { get; init; }

    /// <summary>
    /// Gets the NPS classification.
    /// </summary>
    public string NpsClassification { get; init; } = string.Empty;

    /// <summary>
    /// Gets or initializes a value indicating whether the detractor recovery alert triggered applies.
    /// </summary>
    public bool DetractorRecoveryAlertTriggered { get; init; }

    /// <summary>
    /// Gets the recovery action owner.
    /// </summary>
    public string? RecoveryActionOwner { get; init; }

    /// <summary>
    /// Gets the recovery resolution status.
    /// </summary>
    public string RecoveryResolutionStatus { get; init; } = string.Empty;

    /// <summary>
    /// Gets the ISO 9001 clause ref.
    /// </summary>
    public string Iso9001ClauseRef { get; init; } = string.Empty;

    /// <summary>
    /// Gets the ISO 9001 satisfaction index.
    /// </summary>
    public decimal Iso9001SatisfactionIndex { get; init; }

    /// <summary>
    /// Gets the verbatim feedback.
    /// </summary>
    public string? VerbatimFeedback { get; init; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}

// <copyright file="SbcPostDeliverySurveyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.BoundedContext.Surveys;

/// <summary>
/// A post-delivery survey, as the sales bounded context API returns it.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="TenantId">The tenant that owns the record.</param>
/// <param name="DossierId">The dossier identifier.</param>
/// <param name="DdtInvoiceId">The DDT invoice identifier.</param>
/// <param name="SurveyCode">The survey code.</param>
/// <param name="TriggerEvent">The trigger event.</param>
/// <param name="NpsScore">The NPS score.</param>
/// <param name="CsatScore">The CSAT score.</param>
/// <param name="CesScore">The CES score.</param>
/// <param name="NpsClassification">The NPS classification.</param>
/// <param name="DetractorRecoveryAlertTriggered">The detractor recovery alert triggered.</param>
/// <param name="RecoveryActionOwner">The recovery action owner.</param>
/// <param name="RecoveryResolutionStatus">The recovery resolution status.</param>
/// <param name="Iso9001ClauseRef">The ISO 9001 clause ref.</param>
/// <param name="Iso9001SatisfactionIndex">The ISO 9001 satisfaction index.</param>
/// <param name="VerbatimFeedback">The verbatim feedback.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="UpdatedAt">The time of the last change.</param>
public sealed record SbcPostDeliverySurveyDto(
    Guid Id,
    Guid? TenantId,
    Guid? DossierId,
    Guid? DdtInvoiceId,
    string SurveyCode,
    string TriggerEvent,
    int NpsScore,
    int CsatScore,
    int CesScore,
    string NpsClassification,
    bool DetractorRecoveryAlertTriggered,
    string? RecoveryActionOwner,
    string RecoveryResolutionStatus,
    [property: JsonPropertyName("iso9001_clause_ref")] string Iso9001ClauseRef,
    [property: JsonPropertyName("iso9001_satisfaction_index"), FixedScaleDecimal(2)] decimal Iso9001SatisfactionIndex,
    string? VerbatimFeedback,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);

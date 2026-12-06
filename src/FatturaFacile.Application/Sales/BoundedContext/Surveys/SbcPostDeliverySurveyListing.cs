// <copyright file="SbcPostDeliverySurveyListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Sales.BoundedContext;

namespace FatturaFacile.Application.Sales.BoundedContext.Surveys;

/// <summary>
/// Listing rules of the post-delivery survey records: the grid columns and the order.
/// </summary>
public sealed class SbcPostDeliverySurveyListing : ISbcListing<SbcPostDeliverySurvey>
{
    /// <summary>
    /// Gets the grid columns.
    /// </summary>
    public static GridColumnMap<SbcPostDeliverySurvey> Columns { get; } = new GridColumnMap<SbcPostDeliverySurvey>()
        .Add("id", e => e.Id)
        .Add("dossier_id", e => e.DossierId)
        .Add("ddt_invoice_id", e => e.DdtInvoiceId)
        .Add("survey_code", e => e.SurveyCode)
        .Add("trigger_event", e => e.TriggerEvent)
        .Add("nps_score", e => e.NpsScore)
        .Add("csat_score", e => e.CsatScore)
        .Add("ces_score", e => e.CesScore)
        .Add("nps_classification", e => e.NpsClassification)
        .Add("detractor_recovery_alert_triggered", e => e.DetractorRecoveryAlertTriggered)
        .Add("recovery_action_owner", e => e.RecoveryActionOwner)
        .Add("recovery_resolution_status", e => e.RecoveryResolutionStatus)
        .Add("iso9001_clause_ref", e => e.Iso9001ClauseRef)
        .Add("iso9001_satisfaction_index", e => e.Iso9001SatisfactionIndex)
        .Add("verbatim_feedback", e => e.VerbatimFeedback)
        .Add("created_at", e => e.CreatedAt);

    /// <inheritdoc/>
    public static IOrderedQueryable<SbcPostDeliverySurvey> Order(IQueryable<SbcPostDeliverySurvey> query) =>
        query.OrderByDescending(e => e.CreatedAt).ThenBy(e => e.Id);
}

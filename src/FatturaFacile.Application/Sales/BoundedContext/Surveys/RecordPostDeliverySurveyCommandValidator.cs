// <copyright file="RecordPostDeliverySurveyCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Sales.BoundedContext.Surveys;

/// <summary>
/// Validates <see cref="RecordPostDeliverySurveyCommand"/> with the rules of the Laravel form request.
/// </summary>
public sealed class RecordPostDeliverySurveyCommandValidator : AbstractValidator<RecordPostDeliverySurveyCommand>
{
    private static readonly string[] TriggerEventValues = ["post_delivery_ddt", "post_support_ticket", "post_onboarding"];

    /// <summary>
    /// Initializes a new instance of the <see cref="RecordPostDeliverySurveyCommandValidator"/> class.
    /// </summary>
    public RecordPostDeliverySurveyCommandValidator()
    {
        this.OptionalText(c => c.SurveyCode.Value, "survey_code", 40);
        this.OptionalChoice(c => c.TriggerEvent.Value, "trigger_event", TriggerEventValues);
        this.RequiredInteger(c => c.NpsScore.Value, "nps_score", min: 0, max: 10);
        this.RequiredInteger(c => c.CsatScore.Value, "csat_score", min: 1, max: 5);
        this.OptionalInteger(c => c.CesScore.Value, "ces_score", min: 1, max: 7);
        this.OptionalText(c => c.RecoveryActionOwner.Value, "recovery_action_owner", 120);
        this.OptionalText(c => c.Iso9001ClauseRef.Value, "iso9001_clause_ref", 40);
        this.OptionalText(c => c.VerbatimFeedback.Value, "verbatim_feedback", 1000);
    }
}

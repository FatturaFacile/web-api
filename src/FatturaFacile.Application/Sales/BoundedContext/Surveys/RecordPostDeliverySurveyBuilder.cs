// <copyright file="RecordPostDeliverySurveyBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales.BoundedContext;

namespace FatturaFacile.Application.Sales.BoundedContext.Surveys;

/// <summary>
/// Builds a post-delivery survey (Laravel "RecordPostDeliverySurveyHandler"): classifies the NPS respondent, raises a detractor
/// recovery alert for a detractor or an unhappy customer (CSAT 2 or less) and computes the ISO 9001 satisfaction index.
/// </summary>
public sealed class RecordPostDeliverySurveyBuilder : ISbcRecordBuilder<RecordPostDeliverySurveyCommand, SbcPostDeliverySurvey>
{
    private const int PromoterScore = 9;
    private const int PassiveScore = 7;
    private const int UnhappyCsat = 2;
    private const decimal NpsWeight = 5m;
    private const decimal CsatWeight = 10m;

    /// <summary>
    /// Classifies a respondent from the NPS score: 9 and 10 promote, 7 and 8 are passive, the rest detract.
    /// </summary>
    /// <param name="nps">The NPS score.</param>
    /// <returns>The category code.</returns>
    public static string Classify(int nps)
    {
        return nps switch
        {
            >= PromoterScore => NpsRespondentCategories.Promoter,
            >= PassiveScore => NpsRespondentCategories.Passive,
            _ => NpsRespondentCategories.Detractor,
        };
    }

    /// <inheritdoc/>
    public Task<SbcPostDeliverySurvey> BuildAsync(RecordPostDeliverySurveyCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        var nps = Math.Clamp(command.NpsScore.Value ?? 9, 0, 10);
        var csat = Math.Clamp(command.CsatScore.Value ?? 5, 1, 5);
        var ces = Math.Clamp(command.CesScore.Value ?? 6, 1, 7);
        var classification = Classify(nps);
        var alert = string.Equals(classification, NpsRespondentCategories.Detractor, StringComparison.Ordinal) || csat <= UnhappyCsat;
        var survey = new SbcPostDeliverySurvey
        {
            DossierId = command.DossierId.Value,
            DdtInvoiceId = command.DdtInvoiceId.Value,
            SurveyCode = command.SurveyCode.Value ?? SbcCodes.Next("SRV-", 6),
            TriggerEvent = command.TriggerEvent.Value ?? "post_delivery_ddt",
            NpsScore = nps,
            CsatScore = csat,
            CesScore = ces,
            NpsClassification = classification,
            DetractorRecoveryAlertTriggered = alert,
            RecoveryActionOwner = alert ? command.RecoveryActionOwner.Value ?? "Customer Success Manager" : null,
            RecoveryResolutionStatus = alert ? "alert_open" : "none",
            Iso9001ClauseRef = command.Iso9001ClauseRef.Value ?? "ISO-9001:2015-9.1.2",
            Iso9001SatisfactionIndex = SbcMoney.Round((nps * NpsWeight) + (csat * CsatWeight), 2),
            VerbatimFeedback = command.VerbatimFeedback.Value,
        };
        return Task.FromResult(survey);
    }
}

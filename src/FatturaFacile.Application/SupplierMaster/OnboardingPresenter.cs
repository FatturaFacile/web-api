// <copyright file="OnboardingPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierMaster;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>Presents an onboarding with the questionnaire.</summary>
/// <param name="answers">The answers.</param>
public sealed class OnboardingPresenter(IRepository<SupplierOnboardingAnswer> answers)
{
    /// <summary>Presents an onboarding.</summary>
    /// <param name="onboarding">The onboarding.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view.</returns>
    public Task<OnboardingDto> PresentAsync(SupplierOnboarding onboarding, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(onboarding);
        return PresentCoreAsync(onboarding, cancellationToken);
    }

    private static JsonElement? Parse(string? json)
    {
        if (json is null)
        {
            return null;
        }

        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }

    private async Task<OnboardingDto> PresentCoreAsync(SupplierOnboarding onboarding, CancellationToken cancellationToken)
    {
        var id = onboarding.Id;
        var held = (await answers.ListAsync(a => a.OnboardingId == id, cancellationToken).ConfigureAwait(false))
            .GroupBy(a => a.QuestionId).ToDictionary(g => g.Key, g => g.First());
        var questions = EsgCatalog.Questions
            .Select(q => new OnboardingQuestionDto(
                q.Id,
                q.Code,
                q.Pillar,
                q.QuestionType,
                q.Weight,
                q.IsRequired,
                q.RequiresEvidence,
                q.Options,
                q.NumericRules,
                q.LabelKey,
                held.TryGetValue(q.Id, out var a) ? new OnboardingAnswerDto(Parse(a.Value), a.EvidenceAttachmentId, a.Score) : null))
            .ToList();
        return new OnboardingDto(
            onboarding.Id,
            onboarding.SupplierId,
            onboarding.Status,
            new QuestionnaireDto(EsgCatalog.Id, EsgCatalog.Code, EsgCatalog.Version, EsgCatalog.TitleKey),
            Parse(onboarding.Checklist),
            Parse(onboarding.PillarScores),
            onboarding.OverallScore,
            onboarding.SubmittedAt,
            onboarding.DecidedAt,
            onboarding.DecisionNotes,
            Parse(onboarding.Signoff),
            questions);
    }
}

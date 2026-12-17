// <copyright file="GetInspectionLookupsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Quality;
using MediatR;

namespace FatturaFacile.Application.Quality.ControlPlans;

/// <summary>Handles <see cref="GetInspectionLookupsQuery"/>.</summary>
public sealed class GetInspectionLookupsQueryHandler : IRequestHandler<GetInspectionLookupsQuery, InspectionLookupsDto>
{
    /// <inheritdoc />
    public Task<InspectionLookupsDto> Handle(GetInspectionLookupsQuery request, CancellationToken cancellationToken) =>
        Task.FromResult(new InspectionLookupsDto
        {
            TriggerStages = QualityInspectionVocabulary.TriggerStages,
            SamplingMethods = QualityInspectionVocabulary.SamplingMethods,
            CheckTypes = QualityInspectionVocabulary.CheckTypes,
            AqlLevels = AqlSamplingPlan.Series,
            InspectionLevels = QualityInspectionVocabulary.InspectionLevels,
            InspectionStatuses = QualityInspectionVocabulary.Statuses,
            InspectionResults = QualityInspectionVocabulary.Results,
            NcrSources = QualityInspectionVocabulary.NcrSources,
            NcrSeverities = QualityInspectionVocabulary.NcrSeverities,
            NcrDispositions = QualityInspectionVocabulary.NcrDispositions,
            NcrStatuses = QualityInspectionVocabulary.NcrStatuses,
            EightDStatuses = QualityInspectionVocabulary.EightDStatuses,
            EightDDisciplines = QualityInspectionVocabulary.EightDDisciplines,
            ActionKinds = QualityInspectionVocabulary.ActionKinds,
            ActionStatuses = QualityInspectionVocabulary.ActionStatuses,
            FishboneCategories = QualityInspectionVocabulary.FishboneCategories,
            VerificationOutcomes = QualityInspectionVocabulary.VerificationOutcomes,
            CertificateTypes = QualityInspectionVocabulary.CertificateTypes,
        });
}

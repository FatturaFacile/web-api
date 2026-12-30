// <copyright file="GetBeekeepingLookupsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Beekeeping;
using MediatR;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Handles <see cref="GetBeekeepingLookupsQuery"/>.
/// </summary>
public sealed class GetBeekeepingLookupsQueryHandler : IRequestHandler<GetBeekeepingLookupsQuery, BeekeepingLookupsDto>
{
    /// <inheritdoc/>
    public Task<BeekeepingLookupsDto> Handle(GetBeekeepingLookupsQuery request, CancellationToken cancellationToken)
    {
        var window = new BeekeepingCensusWindowDto(BeekeepingParameters.CensusWindowStart, BeekeepingParameters.CensusWindowEnd);
        return Task.FromResult(new BeekeepingLookupsDto
        {
            Countries = BeekeepingVocabulary.Countries,
            ApiaryTypes = BeekeepingVocabulary.ApiaryTypes,
            HiveTypes = BeekeepingVocabulary.HiveTypes,
            HiveOrigins = BeekeepingVocabulary.HiveOrigins,
            HiveStatuses = BeekeepingVocabulary.HiveStatuses,
            QueenStatuses = BeekeepingVocabulary.QueenStatuses,
            GeneticLines = BeekeepingVocabulary.GeneticLines,
            BotanicalOrigins = BeekeepingVocabulary.BotanicalOrigins,
            TreatmentProducts = [.. BeekeepingVocabulary.TreatmentProducts.Select(p => new BeekeepingTreatmentProductDto(p.Product, p.Substance, p.WithdrawalDays))],
            MovementKinds = BeekeepingVocabulary.MovementKinds,
            MovementSubjects = BeekeepingVocabulary.MovementSubjects,
            MovementStatuses = BeekeepingVocabulary.MovementStatuses,
            ProductKinds = BeekeepingVocabulary.ProductKinds,
            SaleChannels = BeekeepingVocabulary.SaleChannels,
            TaxRegimes = BeekeepingVocabulary.TaxRegimes,
            FeedingTypes = BeekeepingVocabulary.FeedingTypes,
            VarroaCountTypes = BeekeepingVocabulary.VarroaCountTypes,
            QueenColors = QueenMarking.ByLastDigit,
            JarFormatsG = BeekeepingVocabulary.JarFormatsG,
            Parameters = new BeekeepingParametersDto
            {
                ForagingRadiusM = BeekeepingParameters.ForagingRadiusM,
                MoistureWarning = BeekeepingParameters.MoistureWarning,
                MoistureLimit = BeekeepingParameters.MoistureLimit,
                HmfWarning = BeekeepingParameters.HmfWarning,
                HmfLimit = BeekeepingParameters.HmfLimit,
                BestBeforeMonths = BeekeepingParameters.BestBeforeMonths,
                Census = new Dictionary<string, BeekeepingCensusWindowDto>(StringComparer.Ordinal) { ["IT"] = window, ["CH"] = window },
                ChReducedRate = BeekeepingParameters.SwissReducedRate,
                ChStandardRate = BeekeepingParameters.SwissStandardRate,
            },
        });
    }
}

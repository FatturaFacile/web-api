// <copyright file="GetCustomsStatisticsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Customs.Dossiers;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Customs.Assessments;

/// <summary>Handles <see cref="GetCustomsStatisticsQuery"/>.</summary>
/// <param name="decisions">The decisions.</param>
public sealed class GetCustomsStatisticsQueryHandler(IRepository<CustomsAssessmentDecision> decisions)
    : IRequestHandler<GetCustomsStatisticsQuery, IReadOnlyList<CustomsStatisticsRowDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CustomsStatisticsRowDto>> Handle(GetCustomsStatisticsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<CustomsStatisticsRowDto>> HandleCoreAsync(GetCustomsStatisticsQuery request, CancellationToken cancellationToken)
    {
        var (from, to) = (request.DateFrom!.Value, request.DateTo!.Value);
        var found = await decisions.ListAsync(d => d.DocumentDate >= from && d.DocumentDate <= to, cancellationToken).ConfigureAwait(false);
        return
        [
            .. found
                .GroupBy(d => (Month: d.DocumentDate.ToString("yyyy-MM", CultureInfo.InvariantCulture), d.Direction, d.DocumentType))
                .OrderBy(g => g.Key.Month, StringComparer.Ordinal)
                .ThenBy(g => g.Key.Direction, StringComparer.Ordinal)
                .ThenBy(g => g.Key.DocumentType, StringComparer.Ordinal)
                .Select(g => new CustomsStatisticsRowDto(
                    g.Key.Month,
                    g.Key.Direction,
                    g.Key.DocumentType,
                    g.Count(),
                    CustomsDossierCalculator.Round(g.Sum(d => d.DutyAmount)),
                    CustomsDossierCalculator.Round(g.Sum(d => d.VatAmount)))),
        ];
    }
}

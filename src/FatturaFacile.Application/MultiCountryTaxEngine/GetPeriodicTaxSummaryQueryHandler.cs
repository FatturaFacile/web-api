// <copyright file="GetPeriodicTaxSummaryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.MultiCountryTaxEngine;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.MultiCountryTaxEngine;

/// <summary>Handles <see cref="GetPeriodicTaxSummaryQuery"/>.</summary>
/// <param name="submissions">The records.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetPeriodicTaxSummaryQueryHandler(IRepository<ViDaDrrSubmission> submissions, IMapper mapper)
    : IRequestHandler<GetPeriodicTaxSummaryQuery, PeriodicSummaryDto>
{
    /// <inheritdoc/>
    public async Task<PeriodicSummaryDto> Handle(GetPeriodicTaxSummaryQuery request, CancellationToken cancellationToken)
    {
        var rows = await submissions.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var ordered = rows.OrderByDescending(r => r.SupplyDate).ThenByDescending(r => r.Id).ToList();
        return new PeriodicSummaryDto
        {
            OssCountryBreakdown =
            [
                .. ordered
                    .Where(r => string.Equals(r.Regime, MultiCountryRegimes.Oss, StringComparison.Ordinal))
                    .GroupBy(r => r.BuyerCountry, StringComparer.Ordinal)
                    .Select(g => new OssCountryBreakdownDto
                    {
                        CountryCode = g.Key,
                        TaxableAmount = g.Sum(r => r.TaxableAmount),
                        TaxAmount = g.Sum(r => r.TaxAmount),
                        TransactionCount = g.Count(),
                    }),
            ],
            VidaDrrSubmissions = [.. ordered.Select(mapper.Map<ViDaDrrSubmissionDto>)],
            Totals = new PeriodicTotalsDto
            {
                TaxableAmount = ordered.Sum(r => r.TaxableAmount),
                TaxAmount = ordered.Sum(r => r.TaxAmount),
                SubmissionCount = ordered.Count,
            },
        };
    }
}

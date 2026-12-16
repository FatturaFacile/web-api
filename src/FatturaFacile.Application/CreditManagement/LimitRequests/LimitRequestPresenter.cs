// <copyright file="LimitRequestPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.CreditManagement.Scoring;
using FatturaFacile.Domain.CreditManagement;

namespace FatturaFacile.Application.CreditManagement.LimitRequests;

/// <summary>Builds the answer of a credit limit request with the name of its customer.</summary>
/// <param name="source">The customer reader.</param>
/// <param name="mapper">The mapper.</param>
public sealed class LimitRequestPresenter(CustomerScoringSource source, IMapper mapper)
{
    /// <summary>Builds the answer of a request.</summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The request with the name of its customer.</returns>
    public Task<LimitRequestDto> PresentAsync(CreditLimitRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return PresentCoreAsync(request, cancellationToken);
    }

    private async Task<LimitRequestDto> PresentCoreAsync(CreditLimitRequest request, CancellationToken cancellationToken)
    {
        var names = await source.NamesAsync([request.CustomerId], cancellationToken).ConfigureAwait(false);
        return mapper.Map<LimitRequestDto>(request) with { CustomerName = names.GetValueOrDefault(request.CustomerId) };
    }
}

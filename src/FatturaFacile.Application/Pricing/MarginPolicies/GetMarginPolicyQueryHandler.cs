// <copyright file="GetMarginPolicyQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Pricing.Common;
using FatturaFacile.Domain.Pricing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Pricing.MarginPolicies;

/// <summary>
/// Handles <see cref="GetMarginPolicyQuery"/>.
/// </summary>
/// <param name="policies">The margin policies.</param>
public sealed class GetMarginPolicyQueryHandler(IRepository<MarginPolicy> policies) : IRequestHandler<GetMarginPolicyQuery, MarginPolicyDto>
{
    /// <inheritdoc/>
    public Task<MarginPolicyDto> Handle(GetMarginPolicyQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MarginPolicyDto> HandleCoreAsync(GetMarginPolicyQuery request, CancellationToken cancellationToken)
    {
        var policy = await policies.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw PricingErrors.MarginPolicy();
        return MarginPolicyPresenter.Present(policy);
    }
}

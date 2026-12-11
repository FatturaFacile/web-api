// <copyright file="GetDunningPolicyQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SubscriptionBilling.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SubscriptionBilling;
using MediatR;

namespace FatturaFacile.Application.SubscriptionBilling.Dunning;

/// <summary>
/// Handles <see cref="GetDunningPolicyQuery"/> (Laravel "DunningService::policy"): the default policy first, then the oldest.
/// </summary>
/// <param name="policies">The dunning policies.</param>
public sealed class GetDunningPolicyQueryHandler(IRepository<DunningPolicy> policies) : IRequestHandler<GetDunningPolicyQuery, DunningPolicyDto>
{
    /// <inheritdoc/>
    public Task<DunningPolicyDto> Handle(GetDunningPolicyQuery request, CancellationToken cancellationToken) => HandleCoreAsync(cancellationToken);

    private async Task<DunningPolicyDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var all = await policies.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var policy = all.OrderByDescending(p => p.IsDefault).ThenBy(p => p.CreatedAt).FirstOrDefault();
        return policy is null ? DunningPolicyPresenter.Builtin() : DunningPolicyPresenter.Present(policy);
    }
}

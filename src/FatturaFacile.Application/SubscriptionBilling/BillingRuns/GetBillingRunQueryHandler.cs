// <copyright file="GetBillingRunQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SubscriptionBilling.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SubscriptionBilling;
using MediatR;

namespace FatturaFacile.Application.SubscriptionBilling.BillingRuns;

/// <summary>
/// Handles <see cref="GetBillingRunQuery"/>.
/// </summary>
/// <param name="runs">The billing runs.</param>
public sealed class GetBillingRunQueryHandler(IRepository<SubscriptionBillingRun> runs) : IRequestHandler<GetBillingRunQuery, BillingRunDto>
{
    /// <inheritdoc/>
    public Task<BillingRunDto> Handle(GetBillingRunQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BillingRunDto> HandleCoreAsync(GetBillingRunQuery request, CancellationToken cancellationToken)
    {
        var run = await runs.GetByIdAsync(request.BillingRunId, cancellationToken).ConfigureAwait(false) ?? throw SubscriptionBillingErrors.BillingRunNotFound();
        return BillingRunDto.From(run);
    }
}

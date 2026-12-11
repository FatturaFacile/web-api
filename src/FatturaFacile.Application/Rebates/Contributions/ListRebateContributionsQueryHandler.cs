// <copyright file="ListRebateContributionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Rebates.Common;
using FatturaFacile.Domain.Rebates;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Rebates.Contributions;

/// <summary>
/// Handles <see cref="ListRebateContributionsQuery"/>.
/// </summary>
/// <param name="agreements">The agreements.</param>
/// <param name="contributions">The contributions.</param>
public sealed class ListRebateContributionsQueryHandler(IRepository<RebateAgreement> agreements, IRepository<RebateContribution> contributions)
    : IRequestHandler<ListRebateContributionsQuery, IReadOnlyList<RebateContributionDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<RebateContributionDto>> Handle(ListRebateContributionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<RebateContributionDto>> HandleCoreAsync(ListRebateContributionsQuery request, CancellationToken cancellationToken)
    {
        if (!await agreements.AnyAsync(a => a.Id == request.AgreementId, cancellationToken).ConfigureAwait(false))
        {
            throw RebateErrors.AgreementNotFound();
        }

        var rows = await contributions.ListAsync(c => c.AgreementId == request.AgreementId, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(c => c.DueOn).ThenBy(c => c.Id).Select(RebateAgreementReader.Present)];
    }
}

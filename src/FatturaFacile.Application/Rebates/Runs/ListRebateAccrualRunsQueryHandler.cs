// <copyright file="ListRebateAccrualRunsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Rebates.Common;
using FatturaFacile.Domain.Rebates;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Rebates.Runs;

/// <summary>
/// Handles <see cref="ListRebateAccrualRunsQuery"/>.
/// </summary>
/// <param name="agreements">The agreements.</param>
/// <param name="runs">The accrual runs.</param>
/// <param name="lines">The accrual run lines.</param>
public sealed class ListRebateAccrualRunsQueryHandler(IRepository<RebateAgreement> agreements, IRepository<RebateAccrualRun> runs, IRepository<RebateAccrualLine> lines)
    : IRequestHandler<ListRebateAccrualRunsQuery, IReadOnlyList<RebateAccrualRunDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<RebateAccrualRunDto>> Handle(ListRebateAccrualRunsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<RebateAccrualRunDto>> HandleCoreAsync(ListRebateAccrualRunsQuery request, CancellationToken cancellationToken)
    {
        if (!await agreements.AnyAsync(a => a.Id == request.AgreementId, cancellationToken).ConfigureAwait(false))
        {
            throw RebateErrors.AgreementNotFound();
        }

        var found = (await runs.ListAsync(r => r.AgreementId == request.AgreementId, cancellationToken).ConfigureAwait(false)).OrderByDescending(r => r.PeriodEnd).ThenByDescending(r => r.Id).ToList();
        var ids = found.ConvertAll(r => r.Id);
        var attributed = (await lines.ListAsync(l => ids.Contains(l.AccrualRunId), cancellationToken).ConfigureAwait(false)).ToLookup(l => l.AccrualRunId);
        return [.. found.Select(r => RebatePresenter.Present(r, attributed[r.Id]))];
    }
}

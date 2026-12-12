// <copyright file="ListRebateAccrualsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Rebates.Common;
using FatturaFacile.Domain.Rebates;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Rebates.Accruals;

/// <summary>
/// Handles <see cref="ListRebateAccrualsQuery"/>.
/// </summary>
/// <param name="agreements">The agreements.</param>
/// <param name="accruals">The accruals.</param>
public sealed class ListRebateAccrualsQueryHandler(IRepository<RebateAgreement> agreements, IRepository<RebateAccrual> accruals)
    : IRequestHandler<ListRebateAccrualsQuery, IReadOnlyList<RebateAccrualDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<RebateAccrualDto>> Handle(ListRebateAccrualsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<RebateAccrualDto>> HandleCoreAsync(ListRebateAccrualsQuery request, CancellationToken cancellationToken)
    {
        if (!await agreements.AnyAsync(a => a.Id == request.AgreementId, cancellationToken).ConfigureAwait(false))
        {
            throw RebateErrors.AgreementNotFound();
        }

        var rows = await accruals.ListAsync(a => a.AgreementId == request.AgreementId, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(a => a.AsOf).ThenBy(a => a.Id).Select(RebatePresenter.Present)];
    }
}

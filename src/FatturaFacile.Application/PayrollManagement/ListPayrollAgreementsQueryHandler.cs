// <copyright file="ListPayrollAgreementsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="ListPayrollAgreementsQuery"/>.</summary>
/// <param name="agreements">The agreements.</param>
/// <param name="finder">The agreement finder.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListPayrollAgreementsQueryHandler(IRepository<PayrollCollectiveAgreement> agreements, PayrollAgreements finder, IGridQuery gridQuery)
    : IRequestHandler<ListPayrollAgreementsQuery, GridResult<PayrollCollectiveAgreementDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<PayrollCollectiveAgreementDto>> Handle(ListPayrollAgreementsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<PayrollCollectiveAgreementDto>> HandleCoreAsync(ListPayrollAgreementsQuery request, CancellationToken cancellationToken)
    {
        var ordered = agreements.Query().OrderBy(a => a.Code);
        var result = await gridQuery.ExecuteAsync(ordered, PayrollListing.Agreements, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        var map = await finder.LevelMapperAsync(cancellationToken).ConfigureAwait(false);
        return result.Map(map);
    }
}

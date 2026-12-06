// <copyright file="GetSupplierScorecardQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// Computes the scorecard of a quarter and stores it (Laravel "SupplierEvaluationController::scorecard").
/// </summary>
/// <param name="access">The supplier access.</param>
/// <param name="builder">The scorecard builder.</param>
/// <param name="calendar">The calendar of the tenant.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GetSupplierScorecardQueryHandler(SupplierAccess access, SupplierScorecardBuilder builder, ITenantCalendar calendar, IUnitOfWork unitOfWork)
    : IRequestHandler<GetSupplierScorecardQuery, SupplierScorecardDto>
{
    /// <inheritdoc />
    public Task<SupplierScorecardDto> Handle(GetSupplierScorecardQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SupplierScorecardDto> HandleCoreAsync(GetSupplierScorecardQuery request, CancellationToken cancellationToken)
    {
        var supplier = await access.RequireAsync(request.SupplierId, cancellationToken).ConfigureAwait(false);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var year = ProcurementInputs.WholeNumber(request.Year) ?? today.Year;
        var quarter = ProcurementInputs.WholeNumber(request.Quarter) ?? (((today.Month - 1) / 3) + 1);
        var scorecard = await builder.BuildAsync(supplier, year, quarter, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return SupplierScorecardDto.From(scorecard);
    }
}

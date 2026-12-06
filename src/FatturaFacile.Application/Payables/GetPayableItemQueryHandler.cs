// <copyright file="GetPayableItemQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Shows one supplier open item, refreshed from its received document.
/// </summary>
/// <param name="reader">The item reader.</param>
/// <param name="presenter">The item presenter.</param>
/// <param name="calendar">The calendar of the tenant.</param>
/// <param name="unitOfWork">The unit of work, which saves the refreshed balance.</param>
public sealed class GetPayableItemQueryHandler(
    PayableItemReader reader,
    PayableItemPresenter presenter,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork)
    : IRequestHandler<GetPayableItemQuery, PayableItemDto>
{
    /// <inheritdoc />
    public Task<PayableItemDto> Handle(GetPayableItemQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayableItemDto> HandleCoreAsync(GetPayableItemQuery request, CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var row = await reader.FindAsync(request.ItemId, today, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.MapWithHistoryAsync(row, cancellationToken).ConfigureAwait(false);
    }
}

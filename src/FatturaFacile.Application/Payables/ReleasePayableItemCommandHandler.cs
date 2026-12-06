// <copyright file="ReleasePayableItemCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Lifts a dispute or a block with an audited reason (Laravel "OpenItemService::release"). The item goes back to the run it was
/// in, or to open.
/// </summary>
/// <param name="holds">The hold rules of the items.</param>
/// <param name="reader">The item reader.</param>
/// <param name="presenter">The item presenter.</param>
/// <param name="calendar">The calendar of the tenant.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReleasePayableItemCommandHandler(
    PayableItemHolds holds,
    PayableItemReader reader,
    PayableItemPresenter presenter,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ReleasePayableItemCommand, PayableItemDto>
{
    /// <inheritdoc />
    public Task<PayableItemDto> Handle(ReleasePayableItemCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayableItemDto> HandleCoreAsync(ReleasePayableItemCommand request, CancellationToken cancellationToken)
    {
        var item = await holds.ReleaseAsync(request.ItemId, request.Reason.Value, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var rows = await reader.DecorateAsync([item], today, cancellationToken).ConfigureAwait(false);
        return await presenter.MapWithHistoryAsync(rows[0], cancellationToken).ConfigureAwait(false);
    }
}

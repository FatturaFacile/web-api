// <copyright file="HoldOpenItemCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Puts an open item in dispute or under administrative block (Laravel "OpenItemController::dispute" and "block").
/// </summary>
/// <param name="holds">The hold rules of the items.</param>
/// <param name="reader">The item reader.</param>
/// <param name="presenter">The open item presenter.</param>
/// <param name="calendar">The calendar of the tenant.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class HoldOpenItemCommandHandler(
    PayableItemHolds holds,
    PayableItemReader reader,
    OpenItemPresenter presenter,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork)
    : IRequestHandler<HoldOpenItemCommand, OpenItemDto>
{
    /// <inheritdoc />
    public Task<OpenItemDto> Handle(HoldOpenItemCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OpenItemDto> HandleCoreAsync(HoldOpenItemCommand request, CancellationToken cancellationToken)
    {
        var item = await holds.HoldAsync(request.ItemId, request.Dispute, request.Reason.Value!, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var rows = await reader.DecorateAsync([item], today, cancellationToken).ConfigureAwait(false);
        return await presenter.MapOneAsync(rows[0], today, cancellationToken).ConfigureAwait(false);
    }
}

// <copyright file="ReleaseOpenItemCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Lifts a dispute or a block of an open item (Laravel "OpenItemController::release").
/// </summary>
/// <param name="holds">The hold rules of the items.</param>
/// <param name="reader">The item reader.</param>
/// <param name="presenter">The open item presenter.</param>
/// <param name="calendar">The calendar of the tenant.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReleaseOpenItemCommandHandler(
    PayableItemHolds holds,
    PayableItemReader reader,
    OpenItemPresenter presenter,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ReleaseOpenItemCommand, OpenItemDto>
{
    /// <inheritdoc />
    public Task<OpenItemDto> Handle(ReleaseOpenItemCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OpenItemDto> HandleCoreAsync(ReleaseOpenItemCommand request, CancellationToken cancellationToken)
    {
        var item = await holds.ReleaseAsync(request.ItemId, request.Reason.Value, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var rows = await reader.DecorateAsync([item], today, cancellationToken).ConfigureAwait(false);
        return await presenter.MapOneAsync(rows[0], today, cancellationToken).ConfigureAwait(false);
    }
}

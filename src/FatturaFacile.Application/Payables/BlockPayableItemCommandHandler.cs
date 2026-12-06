// <copyright file="BlockPayableItemCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Puts an item in dispute or under administrative block (Laravel "OpenItemService::hold"): it leaves every payment proposal
/// until it is released.
/// </summary>
/// <param name="holds">The hold rules of the items.</param>
/// <param name="reader">The item reader.</param>
/// <param name="presenter">The item presenter.</param>
/// <param name="calendar">The calendar of the tenant.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class BlockPayableItemCommandHandler(
    PayableItemHolds holds,
    PayableItemReader reader,
    PayableItemPresenter presenter,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork)
    : IRequestHandler<BlockPayableItemCommand, PayableItemDto>
{
    /// <inheritdoc />
    public Task<PayableItemDto> Handle(BlockPayableItemCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayableItemDto> HandleCoreAsync(BlockPayableItemCommand request, CancellationToken cancellationToken)
    {
        var dispute = string.Equals(request.Kind.Value, BlockPayableItemCommand.Dispute, StringComparison.Ordinal);
        var item = await holds.HoldAsync(request.ItemId, dispute, request.Reason.Value!, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var rows = await reader.DecorateAsync([item], today, cancellationToken).ConfigureAwait(false);
        return await presenter.MapWithHistoryAsync(rows[0], cancellationToken).ConfigureAwait(false);
    }
}

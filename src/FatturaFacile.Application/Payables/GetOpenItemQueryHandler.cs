// <copyright file="GetOpenItemQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Shows one supplier open item, refreshed from its received document (Laravel "OpenItemController::show").
/// </summary>
/// <param name="reader">The item reader.</param>
/// <param name="presenter">The open item presenter.</param>
/// <param name="calendar">The calendar of the tenant.</param>
/// <param name="unitOfWork">The unit of work, which saves the refreshed balance.</param>
public sealed class GetOpenItemQueryHandler(
    PayableItemReader reader,
    OpenItemPresenter presenter,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork)
    : IRequestHandler<GetOpenItemQuery, OpenItemDto>
{
    /// <inheritdoc />
    public Task<OpenItemDto> Handle(GetOpenItemQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OpenItemDto> HandleCoreAsync(GetOpenItemQuery request, CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var row = await reader.FindAsync(request.ItemId, PayableInputs.Day(request.AsOf) ?? today, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.MapOneAsync(row, today, cancellationToken).ConfigureAwait(false);
    }
}

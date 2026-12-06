// <copyright file="SetOpenItemSkontoTermsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Payables;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Sets or clears the cash discount terms of one document (Laravel "OpenItemService::setSkontoTerms"). The percentage is cut
/// to two decimals, as the Laravel "bcadd" does.
/// </summary>
/// <param name="reader">The item reader.</param>
/// <param name="log">The audit history of the items.</param>
/// <param name="presenter">The open item presenter.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="calendar">The calendar of the tenant.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SetOpenItemSkontoTermsCommandHandler(
    PayableItemReader reader,
    PayableEventLog log,
    OpenItemPresenter presenter,
    ICurrentUserService currentUser,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SetOpenItemSkontoTermsCommand, OpenItemDto>
{
    /// <inheritdoc />
    public Task<OpenItemDto> Handle(SetOpenItemSkontoTermsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OpenItemDto> HandleCoreAsync(SetOpenItemSkontoTermsCommand request, CancellationToken cancellationToken)
    {
        var item = await reader.FindItemAsync(request.ItemId, cancellationToken).ConfigureAwait(false);
        var percentage = request.SkontoPercentage.Value is { } raw ? Math.Truncate(raw * 100m) / 100m : (decimal?)null;
        var days = request.SkontoDays.Value;
        item.SetTerms(percentage, days, item.Notes);
        var context = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["skonto_percentage"] = percentage is { } value ? PayableAmounts.Text(value) : null,
            ["skonto_days"] = days,
        };
        await log.RecordAsync(item, PayableOpenItemEvent.SkontoTermsChanged, item.Status, item.Status, reason: null, currentUser.UserId, context, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var row = await reader.FindAsync(item.Id, today, cancellationToken).ConfigureAwait(false);
        return await presenter.MapOneAsync(row, today, cancellationToken).ConfigureAwait(false);
    }
}

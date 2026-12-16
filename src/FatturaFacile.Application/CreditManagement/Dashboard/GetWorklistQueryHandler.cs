// <copyright file="GetWorklistQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using MediatR;

namespace FatturaFacile.Application.CreditManagement.Dashboard;

/// <summary>Handles <see cref="GetWorklistQuery"/>.</summary>
/// <param name="activity">The collection side.</param>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="currentUser">The authenticated user.</param>
public sealed class GetWorklistQueryHandler(ICreditCollectionActivity activity, ITenantCalendar calendar, ICurrentUserService currentUser)
    : IRequestHandler<GetWorklistQuery, IReadOnlyList<WorklistItemDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<WorklistItemDto>> Handle(GetWorklistQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<WorklistItemDto>> HandleCoreAsync(GetWorklistQuery request, CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var collector = currentUser.UserId;
        if (!request.Mine)
        {
            collector = Guid.TryParse(request.CollectorId, out var parsed) ? parsed : null;
        }

        return await activity.WorklistAsync(today, collector, request.DueOnly, cancellationToken).ConfigureAwait(false);
    }
}

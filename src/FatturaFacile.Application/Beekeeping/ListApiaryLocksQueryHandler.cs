// <copyright file="ListApiaryLocksQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Handles <see cref="ListApiaryLocksQuery"/>.
/// </summary>
/// <param name="apiaries">The apiaries.</param>
/// <param name="hives">The hives.</param>
/// <param name="guard">The withdrawal guard.</param>
/// <param name="clock">The clock.</param>
public sealed class ListApiaryLocksQueryHandler(
    IRepository<Apiary> apiaries,
    IRepository<Hive> hives,
    WithdrawalGuard guard,
    IDateTimeProvider clock)
    : IRequestHandler<ListApiaryLocksQuery, IReadOnlyList<BeekeepingLockDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<BeekeepingLockDto>> Handle(ListApiaryLocksQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<BeekeepingLockDto>> HandleCoreAsync(ListApiaryLocksQuery request, CancellationToken cancellationToken)
    {
        var apiaryId = request.ApiaryId;
        if (!await apiaries.AnyAsync(a => a.Id == apiaryId, cancellationToken).ConfigureAwait(false))
        {
            throw BeekeepingErrors.ApiaryNotFound();
        }

        var today = DateOnly.FromDateTime(clock.UtcNow);
        var locks = await guard.LockedHivesAsync([apiaryId], today, cancellationToken).ConfigureAwait(false);
        var ids = locks.Keys.ToList();
        var locked = await hives.ListAsync(h => ids.Contains(h.Id), cancellationToken).ConfigureAwait(false);

        return
        [
            .. locked.OrderBy(h => h.Code, StringComparer.Ordinal).Select(h => new BeekeepingLockDto(
                h.Id,
                h.Code,
                locks[h.Id].WithdrawalEndDate,
                locks[h.Id].Product,
                Math.Max(0, locks[h.Id].WithdrawalEndDate.DayNumber - today.DayNumber))),
        ];
    }
}

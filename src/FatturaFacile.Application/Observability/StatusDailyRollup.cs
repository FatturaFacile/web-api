// <copyright file="StatusDailyRollup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Observability;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Observability;

/// <summary>Recomputes the availability of today for every component with data; past days stay as they were.</summary>
/// <param name="days">The daily availability.</param>
/// <param name="slo">The objectives.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class StatusDailyRollup(IRepository<StatusDay> days, SloCalculator slo, IUnitOfWork unitOfWork, IDateTimeProvider clock)
{
    /// <summary>Records today.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task RecordAsync(CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var today = DateOnly.FromDateTime(now);
        var measured = await slo.AvailabilitySinceAsync(now.Date, cancellationToken).ConfigureAwait(false);
        var existing = await days.ListAsync(d => d.Day == today, cancellationToken).ConfigureAwait(false);
        foreach (var (component, availability) in measured)
        {
            var row = existing.FirstOrDefault(d => string.Equals(d.Component, component, StringComparison.Ordinal));
            if (row is null)
            {
                row = new StatusDay { Component = component, Day = today };
                await days.AddAsync(row, cancellationToken).ConfigureAwait(false);
            }
            else
            {
                days.Update(row);
            }

            row.Availability = availability;
            row.UpdatedAt = now;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}

// <copyright file="GetRpHolidaysQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ResourceCapacity;
using MediatR;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Handles <see cref="GetRpHolidaysQuery"/>.</summary>
/// <param name="holidays">The recorded local holidays.</param>
/// <param name="clock">The clock.</param>
public sealed class GetRpHolidaysQueryHandler(
    IRepository<RpLocalHoliday> holidays,
    TimeProvider clock) : IRequestHandler<GetRpHolidaysQuery, IReadOnlyList<RpHolidayDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<RpHolidayDto>> Handle(GetRpHolidaysQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<RpHolidayDto>> HandleCoreAsync(GetRpHolidaysQuery request, CancellationToken cancellationToken)
    {
        var country = string.IsNullOrEmpty(request.Country) ? "CH" : request.Country.ToUpperInvariant();
        var year = int.TryParse(request.Year, NumberStyles.None, CultureInfo.InvariantCulture, out var sent) ? sent : clock.GetUtcNow().Year;
        var local = await holidays.ListAsync(h => h.Country == country && (h.Year == null || h.Year == year), cancellationToken).ConfigureAwait(false);
        return RpHolidayCalendar.Resolve(new RpWorkLocation(country, request.Region, request.Municipality), year, local);
    }
}

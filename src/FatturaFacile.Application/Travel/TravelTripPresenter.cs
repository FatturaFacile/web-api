// <copyright file="TravelTripPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.Travel;

namespace FatturaFacile.Application.Travel;

/// <summary>Builds <see cref="TravelTripDto"/> with the name of the travelling employee.</summary>
/// <param name="mapper">The mapper.</param>
/// <param name="users">The user directory.</param>
public sealed class TravelTripPresenter(IMapper mapper, IUserDirectory users)
{
    /// <summary>Reads the names of the employees.</summary>
    /// <param name="userIds">The users.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The name of every user found.</returns>
    public Task<IReadOnlyDictionary<Guid, string>> NamesAsync(IEnumerable<Guid> userIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(userIds);
        return NamesCoreAsync(userIds, cancellationToken);
    }

    /// <summary>Builds the representation of a trip.</summary>
    /// <param name="trip">The trip.</param>
    /// <param name="names">The names of the employees.</param>
    /// <param name="detail">True to add the itinerary, the per-diem days and the mileage claims.</param>
    /// <returns>The view of the trip.</returns>
    public TravelTripDto Present(TravelTrip trip, IReadOnlyDictionary<Guid, string> names, bool detail)
    {
        ArgumentNullException.ThrowIfNull(trip);
        ArgumentNullException.ThrowIfNull(names);
        var dto = mapper.Map<TravelTripDto>(trip) with
        {
            Employee = names.TryGetValue(trip.UserId, out var name) ? new TravelEmployeeDto(trip.UserId, name) : null,
        };
        return detail ? dto with { Legs = [], PerDiemDays = [], MileageClaims = [] } : dto;
    }

    private async Task<IReadOnlyDictionary<Guid, string>> NamesCoreAsync(IEnumerable<Guid> userIds, CancellationToken cancellationToken)
    {
        var names = new Dictionary<Guid, string>();
        foreach (var id in userIds.Distinct())
        {
            if (await users.FindAsync(id, cancellationToken).ConfigureAwait(false) is { } info)
            {
                names[id] = info.Name;
            }
        }

        return names;
    }
}

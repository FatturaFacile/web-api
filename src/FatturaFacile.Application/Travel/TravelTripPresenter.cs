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

    /// <summary>Builds the representation of a trip, without the itinerary, the per-diem days and the mileage claims.</summary>
    /// <param name="trip">The trip.</param>
    /// <param name="names">The names of the employees.</param>
    /// <returns>The view of the trip.</returns>
    public TravelTripDto Present(TravelTrip trip, IReadOnlyDictionary<Guid, string> names)
    {
        ArgumentNullException.ThrowIfNull(trip);
        ArgumentNullException.ThrowIfNull(names);
        return mapper.Map<TravelTripDto>(trip) with
        {
            Employee = names.TryGetValue(trip.UserId, out var name) ? new TravelEmployeeDto(trip.UserId, name) : null,
        };
    }

    /// <summary>Builds the representation of a single trip with its itinerary, per-diem days and mileage claims.</summary>
    /// <param name="trip">The trip.</param>
    /// <param name="names">The names of the employees.</param>
    /// <param name="legs">The legs of the trip.</param>
    /// <param name="claims">The mileage claims of the trip.</param>
    /// <returns>The view of the trip.</returns>
    public TravelTripDto PresentDetail(TravelTrip trip, IReadOnlyDictionary<Guid, string> names, IEnumerable<TravelLeg> legs, IEnumerable<TravelMileageClaim> claims)
    {
        ArgumentNullException.ThrowIfNull(legs);
        ArgumentNullException.ThrowIfNull(claims);
        return Present(trip, names) with
        {
            Legs = [.. legs.OrderBy(l => l.Sequence).ThenBy(l => l.Id).Select(mapper.Map<TravelLegDto>)],
            PerDiemDays = [],
            MileageClaims = [.. claims.OrderBy(c => c.TravelDate).ThenBy(c => c.Id).Select(mapper.Map<TravelMileageClaimDto>)],
        };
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

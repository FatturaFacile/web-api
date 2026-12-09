// <copyright file="AdventureParksRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AdventureParks.DailyChecks;
using FatturaFacile.Application.AdventureParks.Ppe;
using FatturaFacile.Application.AdventureParks.Slots;
using FatturaFacile.Application.AdventureParks.Tickets;
using FatturaFacile.Application.AdventureParks.Workshops;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FatturaFacile.Application.AdventureParks.Common;

/// <summary>
/// Registers the services of the adventure parks.
/// </summary>
public static class AdventureParksRegistration
{
    /// <summary>Registers the services. The workshop usage checker is a default until the school bookings exist.</summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddAdventureParks(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<PpeLookup>();
        _ = services.AddScoped<PpeRegistrar>();
        _ = services.AddScoped<DailyCheckReader>();
        _ = services.AddScoped<WorkshopCatalogue>();
        _ = services.AddScoped<ParkSettingsReader>();
        _ = services.AddScoped<SlotLookup>();
        _ = services.AddScoped<SlotAvailability>();
        _ = services.AddScoped<TicketReader>();
        services.TryAddScoped<IPpeUsageChecker, PpeAssignmentUsageChecker>();
        services.TryAddScoped<IWorkshopUsageChecker, NoSchoolBookingUsageChecker>();
        return services;
    }
}

// <copyright file="DigitalPreservationInfrastructureRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DigitalPreservation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FatturaFacile.Infrastructure.DigitalPreservation;

/// <summary>Registers the conservator of the digital preservation batches.</summary>
public static class DigitalPreservationInfrastructureRegistration
{
    /// <summary>Registers the infrastructure of the digital preservation module.</summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddDigitalPreservationInfrastructure(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        services.TryAddScoped<IPreservationConservator, DeterministicPreservationConservator>();
        return services;
    }
}

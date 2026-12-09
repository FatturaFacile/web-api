// <copyright file="AcademyRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Academy.Learning;
using FatturaFacile.Application.Academy.Missions;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Academy.Common;

/// <summary>
/// Registers the services of the Academy.
/// </summary>
public static class AcademyRegistration
{
    /// <summary>Registers the services.</summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddAcademy(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<AcademyLearner>();
        _ = services.AddScoped<AcademyProgressReader>();
        _ = services.AddScoped<AcademyCertificateIssuer>();
        _ = services.AddScoped<AcademyMissionCompleter>();
        _ = services.AddScoped<IAcademyErpEventPublisher, AcademyErpEventPublisher>();
        return services;
    }
}

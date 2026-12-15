// <copyright file="CreditScoringRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CreditManagement.Scorecard;
using FatturaFacile.Application.CreditManagement.Scoring;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.CreditManagement;

/// <summary>Registers the services of the credit scoring.</summary>
public static class CreditScoringRegistration
{
    /// <summary>Adds the credit scoring services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddCreditScoring(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<RatingBandCatalogue>();
        _ = services.AddScoped<CustomerScoringSource>();
        _ = services.AddScoped<ScoreHistory>();
        return services;
    }
}

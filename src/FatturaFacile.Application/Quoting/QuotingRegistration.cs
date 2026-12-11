// <copyright file="QuotingRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quoting.Common;
using FatturaFacile.Application.Quoting.Portal;
using FatturaFacile.Application.Quoting.Quotes;
using FatturaFacile.Application.Quoting.Signing;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Quoting;

/// <summary>
/// Registers the services of the quoting module.
/// </summary>
public static class QuotingRegistration
{
    /// <summary>Adds the quoting services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddQuoting(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<QuoteAuditTrail>();
        _ = services.AddScoped<QuoteDraftWriter>();
        _ = services.AddScoped<PublicQuoteGate>();
        _ = services.AddScoped<NativeOtpSignatureProvider>();
        _ = services.AddScoped<QualifiedTspSignatureProvider>();
        _ = services.AddScoped<QuoteSignatureProviders>();
        _ = services.AddScoped<QuoteDocumentWriter>();
        _ = services.AddScoped<QuoteSignatureFinalizer>();
        return services;
    }
}

// <copyright file="QuotingInfrastructureRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Common.Interfaces;
using FatturaFacile.Application.Quoting.Common;
using FatturaFacile.Application.Quoting.Documents;
using FatturaFacile.Application.Quoting.Portal;
using FatturaFacile.Application.Quoting.Signing;
using FatturaFacile.Infrastructure.Hashing;
using FatturaFacile.Infrastructure.Mail;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FatturaFacile.Infrastructure.Quoting;

/// <summary>
/// Registers the infrastructure of the quoting module.
/// </summary>
public static class QuotingInfrastructureRegistration
{
    /// <summary>Adds the settings and the document storage of the quoting module.</summary>
    /// <param name="services">The services.</param>
    /// <param name="configuration">The configuration.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddQuotingInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);
        _ = services.AddOptions<QuotingOptions>().Bind(configuration.GetSection(QuotingOptions.SectionName));
        services.TryAddScoped<IQuoteDocumentStore, FileSystemQuoteDocumentStore>();
        _ = services.AddMemoryCache();
        services.TryAddSingleton<IPasswordHasher, Pbkdf2PasswordHasher>();
        services.TryAddScoped<IProposalSessionStore, MemoryProposalSessionStore>();
        services.TryAddMailer<IQuoteOtpSender, SmtpQuoteOtpSender, LoggingQuoteOtpSender>();
        return services;
    }
}

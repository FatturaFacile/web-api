// <copyright file="AssociationsInfrastructureRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Infrastructure.Mail;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FatturaFacile.Infrastructure.Associations;

/// <summary>Registers the infrastructure of the associations module.</summary>
public static class AssociationsInfrastructureRegistration
{
    private const string OptionsSection = "Associations";

    /// <summary>Binds the module options and registers the file store; a host may register its own first.</summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">The application configuration.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddAssociationsInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);
        _ = services.AddOptions<AssociationOptions>().Bind(configuration.GetSection(OptionsSection));
        _ = services.AddOptions<AssociationStorageOptions>().Bind(configuration.GetSection(AssociationStorageOptions.SectionName));
        services.TryAddScoped<IAssociationFileStore, FileSystemAssociationFileStore>();
        services.TryAddMailer<IAssociationMailer, SmtpAssociationMailer, LoggingAssociationMailer>();
        return services;
    }
}

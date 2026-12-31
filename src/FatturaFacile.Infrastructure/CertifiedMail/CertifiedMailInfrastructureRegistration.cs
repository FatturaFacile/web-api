// <copyright file="CertifiedMailInfrastructureRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CertifiedMail;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FatturaFacile.Infrastructure.CertifiedMail;

/// <summary>Registers the infrastructure of the certified mail module.</summary>
public static class CertifiedMailInfrastructureRegistration
{
    /// <summary>Registers the file store, the connector, the signature verifier and the text extractor; a host may register its own first.</summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">The application configuration.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddCertifiedMailInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);
        _ = services.AddOptions<CertifiedMailStorageOptions>().Bind(configuration.GetSection(CertifiedMailStorageOptions.SectionName));
        _ = services.AddHttpClient(MailboxConnector.HttpClientName)
            .ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler { AllowAutoRedirect = false, UseCookies = false });
        services.TryAddScoped<ICertifiedMailFileStore, FileSystemCertifiedMailFileStore>();
        services.TryAddScoped<ICertifiedMailConnector, MailboxConnector>();
        services.TryAddSingleton<ISignatureVerifier, SmimeSignatureVerifier>();
        services.TryAddSingleton<IAttachmentTextExtractor, PdfPigAttachmentTextExtractor>();
        return services;
    }
}

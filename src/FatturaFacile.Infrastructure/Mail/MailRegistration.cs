// <copyright file="MailRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Reports.Links;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FatturaFacile.Infrastructure.Mail;

/// <summary>Registers the installation mail server and the choice between a sending mailer and its stand-in.</summary>
public static class MailRegistration
{
    /// <summary>Adds the mail transport.</summary>
    /// <param name="services">The services.</param>
    /// <param name="configuration">The configuration.</param>
    /// <returns>The same services.</returns>
    public static IServiceCollection AddMailTransport(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);
        _ = services.AddOptions<MailOptions>()
            .Bind(configuration.GetSection(MailOptions.SectionName))
            .PostConfigure(options => options.FrontendUrl = ApplicationAddress(options, configuration))
            .Validate(
                options => !options.IsConfigured || (!string.IsNullOrWhiteSpace(options.FromAddress) && options.Port is > 0 and <= 65_535 && options.TimeoutSeconds is > 0 and <= 300),
                "Mail:Host needs Mail:FromAddress, a port between 1 and 65535 and a timeout between 1 and 300 seconds.")
            .ValidateOnStart();
        services.TryAddSingleton<IMailTransport, SmtpMailTransport>();
        services.TryAddScoped<MailTexts>();
        return services;
    }

    /// <summary>
    /// Registers a mailer port: the sending implementation when a mail server is configured, the stand-in otherwise. A port
    /// that is already registered is left alone.
    /// </summary>
    /// <typeparam name="TPort">The port.</typeparam>
    /// <typeparam name="TSmtp">The implementation that sends.</typeparam>
    /// <typeparam name="TStandIn">The implementation used without a mail server.</typeparam>
    /// <param name="services">The services.</param>
    public static void TryAddMailer<TPort, TSmtp, TStandIn>(this IServiceCollection services)
        where TPort : class
        where TSmtp : class, TPort
        where TStandIn : class, TPort
    {
        ArgumentNullException.ThrowIfNull(services);
        services.TryAddScoped<TPort>(provider => provider.GetRequiredService<IMailTransport>().IsConfigured
            ? ActivatorUtilities.CreateInstance<TSmtp>(provider)
            : ActivatorUtilities.CreateInstance<TStandIn>(provider));
    }

    private static string ApplicationAddress(MailOptions options, IConfiguration configuration) =>
        new[] { options.FrontendUrl, configuration["App:FrontendUrl"], configuration["Reports:FrontendUrl"] }
            .FirstOrDefault(url => !string.IsNullOrWhiteSpace(url)) ?? new ReportLinkOptions().FrontendUrl;
}

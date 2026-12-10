// <copyright file="SupportBootstrapApiFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// A host with a bootstrap secret and a mail transport that captures the messages.
/// </summary>
public class SupportBootstrapApiFactory : ApiFactory
{
    public const string Secret = "bootstrap-secret-for-tests";

    public CapturingAuthMailer Mailer { get; } = new();

    protected override void ConfigureSettings(IDictionary<string, string?> settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        settings["Bootstrap:Secret"] = Secret;
        settings["RateLimiting:SupportBootstrapPermitsPerMinute"] = "100000";
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        base.ConfigureWebHost(builder);
        _ = builder.ConfigureTestServices(services => services.AddSingleton<IAuthMailer>(Mailer));
    }
}

// <copyright file="IamAccessFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Iam.Pii;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// A host with the self-service registration switched on, a capturing mailer and a fake personal data catalog.
/// </summary>
public sealed class IamAccessFactory : ApiFactory
{
    public CapturingAuthMailer Mailer { get; } = new();

    protected override void ConfigureSettings(IDictionary<string, string?> settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        settings["Auth:AllowRegistration"] = "true";
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        base.ConfigureWebHost(builder);
        _ = builder.ConfigureTestServices(services =>
        {
            _ = services.AddSingleton<IAuthMailer>(Mailer);
            _ = services.AddSingleton<IPiiFieldReader, FakePiiFieldReader>();
        });
    }
}

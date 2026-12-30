// <copyright file="CertifiedMailFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CertifiedMail;
using FatturaFacile.Application.Sdi.Common;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>The API with a fake mail connector, no name resolution and a temporary envelope store.</summary>
public sealed class CertifiedMailFactory : ApiFactory
{
    /// <summary>Gets the fake connector.</summary>
    public FakeCertifiedMailConnector Connector { get; } = new();

    /// <inheritdoc/>
    protected override void ConfigureSettings(IDictionary<string, string?> settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        settings["CertifiedMail:Worker:Enabled"] = "false";
        settings["CertifiedMailStorage:Directory"] = Path.Combine(Path.GetTempPath(), "fatturafacile-tests-certified-mail", Guid.NewGuid().ToString("N"));
    }

    /// <inheritdoc/>
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder.ConfigureTestServices(services =>
        {
            _ = services.AddSingleton<ICertifiedMailConnector>(Connector);
            _ = services.AddSingleton<IPublicHostChecker, AllowAllHostChecker>();
        });
    }
}

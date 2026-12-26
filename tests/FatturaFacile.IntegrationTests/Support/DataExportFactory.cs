// <copyright file="DataExportFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DataExport;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>The API with the export worker off (tests run it themselves), temporary files and test API keys.</summary>
public sealed class DataExportFactory : ApiFactory
{
    /// <summary>Gets the API keys of the test.</summary>
    public FakeReportingApiKeyVerifier Keys { get; } = new();

    /// <inheritdoc/>
    protected override void ConfigureSettings(IDictionary<string, string?> settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        settings["DataExport:Worker:Enabled"] = "false";
        settings["DataExport:Storage:Directory"] = Path.Combine(Path.GetTempPath(), "fatturafacile-tests-data-exports", Guid.NewGuid().ToString("N"));
    }

    /// <inheritdoc/>
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder.ConfigureTestServices(services => services.AddSingleton<IReportingApiKeyVerifier>(Keys));
    }
}

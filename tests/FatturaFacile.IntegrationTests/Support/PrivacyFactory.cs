// <copyright file="PrivacyFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Privacy.Governance.Ropa;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// The test host of the privacy governance endpoints: packages go to a temporary directory and the register export is
/// served by a fake renderer.
/// </summary>
public sealed class PrivacyFactory : ApiFactory
{
    private readonly string _artifacts = Path.Combine(Path.GetTempPath(), "ff-privacy-" + Guid.NewGuid().ToString("N"));

    protected override void ConfigureSettings(IDictionary<string, string?> settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        settings["Privacy:Governance:ArtifactDirectory"] = _artifacts;
        settings["Privacy:Governance:IdentifierHashKey"] = "integration-test-key";
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        base.ConfigureWebHost(builder);
        _ = builder.ConfigureTestServices(services => services.AddSingleton<IRopaRegistryExporter, FakeRopaExporter>());
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing && Directory.Exists(_artifacts))
        {
            Directory.Delete(_artifacts, recursive: true);
        }
    }

    [SuppressMessage("Performance", "CA1812:Avoid uninstantiated internal classes", Justification = "Created by the dependency injection container.")]
    private sealed class FakeRopaExporter : IRopaRegistryExporter
    {
        public Task<RopaExportFile> ExportAsync(string format, IReadOnlyList<RopaRecordDto> records, string companyName, CancellationToken cancellationToken)
        {
            var text = $"{format}|{companyName}|{string.Join(',', records.Select(r => r.ActivityCode))}";
            return Task.FromResult(new RopaExportFile(System.Text.Encoding.UTF8.GetBytes(text), "text/plain", "ropa." + format));
        }
    }
}

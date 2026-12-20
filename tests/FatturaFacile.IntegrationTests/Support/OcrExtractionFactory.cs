// <copyright file="OcrExtractionFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.OcrExtraction;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>An <see cref="ApiFactory"/> with the inbound webhook secret, a small attachment limit, an external engine and a confirmation target.</summary>
public sealed class OcrExtractionFactory : ApiFactory
{
    /// <summary>The secret of the mail gateway.</summary>
    public const string Secret = "ocr-test-secret";

    /// <summary>The domain of the inbound addresses.</summary>
    public const string Domain = "inbox.test";

    /// <inheritdoc/>
    protected override void ConfigureSettings(IDictionary<string, string?> settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        settings["OcrExtraction:InboundWebhookSecret"] = Secret;
        settings["OcrExtraction:InboundEmailDomain"] = Domain;
        settings["OcrExtraction:InboundMaxAttachmentBytes"] = "2000";
    }

    /// <inheritdoc/>
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        base.ConfigureWebHost(builder);
        _ = builder.ConfigureTestServices(services =>
        {
            _ = services.AddScoped<IOcrProvider, FakeOcrProvider>();
            _ = services.AddScoped<IOcrConfirmationTarget, FakeOcrConfirmationTarget>();
        });
    }
}

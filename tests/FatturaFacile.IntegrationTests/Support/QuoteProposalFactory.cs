// <copyright file="QuoteProposalFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quoting.Signing;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// An API host whose one-time codes are captured instead of delivered, with a trust service provider configured.
/// </summary>
public sealed class QuoteProposalFactory : ApiFactory
{
    public const string WebhookSecret = "tsp-test-secret";

    private readonly string _storage = Path.Combine(Path.GetTempPath(), "fatturafacile-tests-quotes", Guid.NewGuid().ToString("N"));

    public CapturingQuoteOtpSender Sender { get; } = new();

    protected override void ConfigureSettings(IDictionary<string, string?> settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        base.ConfigureSettings(settings);
        settings["RateLimiting:QuoteSignaturePermitsPerMinute"] = "100000";
        settings["Quoting:StorageDirectory"] = _storage;
        settings["Quoting:Tsp:Provider"] = "acme-tsp";
        settings["Quoting:Tsp:WebhookSecret"] = WebhookSecret;
        settings["Quoting:Tsp:CeremonyUrl"] = "https://tsp.test/sign";
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        base.ConfigureWebHost(builder);
        _ = builder.ConfigureTestServices(services => services.AddSingleton<IQuoteOtpSender>(Sender));
    }
}

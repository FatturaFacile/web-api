// <copyright file="SignatureFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ElectronicSignature;
using FatturaFacile.Application.Iam.Factors;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// A host for the electronic signature tests: the mail and text message transports are captured and a source of purchase orders is
/// registered, so that the signing links and the one-time codes can be read by the test.
/// </summary>
public class SignatureFactory : ApiFactory
{
    /// <summary>Gets the captured mail transport.</summary>
    public CapturingSignatureNotifier Notifier { get; } = new();

    /// <summary>Gets the captured text message transport.</summary>
    public CapturingSmsSender Sms { get; } = new();

    /// <inheritdoc/>
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        base.ConfigureWebHost(builder);
        _ = builder.ConfigureTestServices(services =>
        {
            _ = services.AddSingleton<ISignatureNotifier>(Notifier);
            _ = services.AddSingleton<ISmsSender>(Sms);
            _ = services.AddSingleton<ISignableDocumentSource, FakeSignableDocumentSource>();
        });
    }
}

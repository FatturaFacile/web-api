// <copyright file="AiDriverFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiOrchestrator.Orchestration;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// The API host with a scripted AI provider driver in place of the default one, which never leaves the installation.
/// </summary>
public sealed class AiDriverFactory : ApiFactory
{
    public ScriptedAiDriver Driver { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        base.ConfigureWebHost(builder);
        _ = builder.ConfigureTestServices(services => services.AddSingleton<IAiProviderDriver>(Driver));
    }
}

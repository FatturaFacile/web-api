// <copyright file="CommunicationFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Infrastructure.Communication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>The API with communication providers that call nothing and always refuse.</summary>
public sealed class CommunicationFactory : ApiFactory
{
    /// <inheritdoc/>
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder.ConfigureTestServices(services => services.AddHttpClient(CommunicationTransport.ClientName).ConfigurePrimaryHttpMessageHandler(() => new RefusingHandler()));
    }

    private sealed class RefusingHandler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.BadRequest) { Content = new StringContent(/*lang=json,strict*/ "{\"message\":\"refused\"}") });
    }
}

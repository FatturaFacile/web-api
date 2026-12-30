// <copyright file="MailboxClients.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable IDISP014 // Test doubles: the clients wrap a scripted handler that lives as long as the test.

namespace FatturaFacile.IntegrationTests.CertifiedMail;

/// <summary>A client factory over one scripted handler.</summary>
/// <param name="handler">The handler.</param>
internal sealed class MailboxClients(HttpMessageHandler handler) : IHttpClientFactory
{
    public HttpClient CreateClient(string name) => new(handler, disposeHandler: false);
}

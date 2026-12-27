// <copyright file="FakeAttachmentHost.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;

namespace FatturaFacile.IntegrationTests.OpenApiInvoice;

/// <summary>An in-memory stand-in of the host of the signed download addresses.</summary>
public sealed class FakeAttachmentHost : HttpMessageHandler
{
    private int _calls;

    /// <summary>Gets the number of downloads.</summary>
    public int Calls => Volatile.Read(ref _calls);

    /// <inheritdoc/>
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        _ = Interlocked.Increment(ref _calls);
        return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent("abc"u8.ToArray()) });
    }
}

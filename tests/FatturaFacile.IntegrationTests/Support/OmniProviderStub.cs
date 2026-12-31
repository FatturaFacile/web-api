// <copyright file="OmniProviderStub.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>The messaging providers as a stub: records the calls and answers without any network.</summary>
public sealed class OmniProviderStub : HttpMessageHandler
{
    /// <summary>Gets the recorded calls, "METHOD address body".</summary>
    public IList<string> Calls { get; } = [];

    /// <summary>Gets or sets a value indicating whether the stub refuses.</summary>
    public bool Refuse { get; set; }

    /// <inheritdoc/>
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return AnswerAsync(request, cancellationToken);
    }

    private async Task<HttpResponseMessage> AnswerAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var sent = request.Content is null ? string.Empty : await request.Content.ReadAsStringAsync(cancellationToken);
        Calls.Add($"{request.Method} {request.RequestUri} {sent}");
        var body = Refuse ? /*lang=json,strict*/ "{\"ok\":false,\"description\":\"Unauthorized\"}" : /*lang=json,strict*/ "{\"ok\":true,\"result\":{\"username\":\"acme_bot\"}}";
        return new HttpResponseMessage(Refuse ? HttpStatusCode.Unauthorized : HttpStatusCode.OK) { Content = new StringContent(body, Encoding.UTF8, "application/json") };
    }
}

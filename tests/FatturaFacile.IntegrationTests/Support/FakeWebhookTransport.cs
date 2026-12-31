// <copyright file="FakeWebhookTransport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Collections.Concurrent;
using FatturaFacile.Application.Integrations.Webhooks;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>A transport that records what would be sent and calls nothing.</summary>
public sealed class FakeWebhookTransport : IWebhookTransport
{
    /// <summary>Gets the recorded posts.</summary>
    public ConcurrentQueue<(Uri Url, string Body, IReadOnlyDictionary<string, string> Headers)> Posts { get; } = new();

    /// <summary>Gets or sets the answer of the next posts.</summary>
    public WebhookResponse Answer { get; set; } = new(200, "ok", Error: null, DurationMs: 3);

    /// <inheritdoc/>
    public Task<bool> IsPublicHostAsync(string host, CancellationToken cancellationToken) =>
        Task.FromResult(!host.EndsWith(".internal", StringComparison.Ordinal));

    /// <inheritdoc/>
    public Task<WebhookResponse> PostAsync(Uri url, string body, IReadOnlyDictionary<string, string> headers, CancellationToken cancellationToken)
    {
        Posts.Enqueue((url, body, headers));
        return Task.FromResult(Answer);
    }
}

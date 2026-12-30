// <copyright file="ScriptedProviderHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Net;

namespace FatturaFacile.IntegrationTests.CollaborationWorkspace;

/// <summary>A provider that answers from a script, records what it receives and calls nothing.</summary>
/// <param name="respond">Maps a request to its response; it may throw to fail the connection.</param>
public sealed class ScriptedProviderHandler(Func<RecordedRequest, HttpResponseMessage> respond) : HttpMessageHandler, IHttpClientFactory
{
    private readonly List<RecordedRequest> _requests = [];

    /// <summary>Gets the requests received so far.</summary>
    public IReadOnlyList<RecordedRequest> Requests => _requests;

    /// <summary>Builds a response with a body.</summary>
    /// <param name="body">The body.</param>
    /// <param name="status">The status.</param>
    /// <returns>The response.</returns>
    public static HttpResponseMessage Answer(string body, HttpStatusCode status = HttpStatusCode.OK) => new(status) { Content = new StringContent(body) };

    /// <inheritdoc/>
    [SuppressMessage("IDisposableAnalyzers.Correctness", "IDISP014:Use a single instance of HttpClient", Justification = "A test double without sockets.")]
    public HttpClient CreateClient(string name) => new(this, disposeHandler: false);

    /// <inheritdoc/>
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var body = request.Content is null ? string.Empty : await request.Content.ReadAsStringAsync(cancellationToken);
        var headers = request.Headers.ToDictionary(h => h.Key, h => string.Join(',', h.Value), StringComparer.OrdinalIgnoreCase);
        var recorded = new RecordedRequest(request.Method, request.RequestUri!, body, headers);
        _requests.Add(recorded);
        return respond(recorded);
    }
}

// <copyright file="IdempotencyRecord.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Platform;

/// <summary>
/// The stored outcome of a mutating request sent with an "Idempotency-Key" header (table "idempotency_keys"). A
/// record without response is a request still in progress.
/// </summary>
public sealed class IdempotencyRecord : IEntity
{
    private readonly Dictionary<string, string> _responseHeaders = [with(StringComparer.OrdinalIgnoreCase)];

    /// <summary>
    /// Initializes a new instance of the <see cref="IdempotencyRecord"/> class for a request that just started.
    /// </summary>
    /// <param name="userId">The user who sent the request.</param>
    /// <param name="tenantId">The active tenant, when any.</param>
    /// <param name="key">The idempotency key.</param>
    /// <param name="method">The HTTP method.</param>
    /// <param name="path">The request path.</param>
    /// <param name="requestHash">The SHA-256 fingerprint of the request.</param>
    /// <param name="expiresAt">The UTC instant after which the record is discarded.</param>
    public IdempotencyRecord(Guid userId, Guid? tenantId, string key, string method, string path, string requestHash, DateTime expiresAt)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        ArgumentException.ThrowIfNullOrWhiteSpace(method);
        ArgumentNullException.ThrowIfNull(path);
        ArgumentException.ThrowIfNullOrWhiteSpace(requestHash);
        Id = Guid.CreateVersion7();
        UserId = userId;
        TenantId = tenantId;
        Key = key;
        Method = method.ToUpperInvariant();
        Path = path;
        RequestHash = requestHash;
        ExpiresAt = expiresAt;
    }

    private IdempotencyRecord()
    {
        Key = string.Empty;
        Method = string.Empty;
        Path = string.Empty;
        RequestHash = string.Empty;
    }

    /// <inheritdoc/>
    public Guid Id { get; private set; }

    /// <summary>
    /// Gets the user who sent the request.
    /// </summary>
    public Guid UserId { get; }

    /// <summary>
    /// Gets the active tenant of the request, when any.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the idempotency key.
    /// </summary>
    public string Key { get; }

    /// <summary>
    /// Gets the HTTP method.
    /// </summary>
    public string Method { get; }

    /// <summary>
    /// Gets the request path.
    /// </summary>
    public string Path { get; }

    /// <summary>
    /// Gets the SHA-256 fingerprint of the request (method, path, query and body).
    /// </summary>
    public string RequestHash { get; }

    /// <summary>
    /// Gets the stored HTTP status, or <see langword="null"/> while the request is in progress.
    /// </summary>
    public int? ResponseStatus { get; private set; }

    /// <summary>
    /// Gets the stored response headers ("Content-Type", "Location", "ETag").
    /// </summary>
    public IReadOnlyDictionary<string, string> ResponseHeaders => _responseHeaders;

    /// <summary>
    /// Gets the stored response body.
    /// </summary>
    public string? ResponseBody { get; private set; }

    /// <summary>
    /// Gets the UTC instant after which the record is discarded.
    /// </summary>
    public DateTime ExpiresAt { get; }

    /// <summary>
    /// Gets a value indicating whether the request is still in progress.
    /// </summary>
    public bool IsInProgress => ResponseStatus is null;

    /// <inheritdoc/>
    public void EnsureIdentity()
    {
        if (Id == Guid.Empty)
        {
            Id = Guid.CreateVersion7();
        }
    }

    /// <summary>
    /// Determines whether the record has expired.
    /// </summary>
    /// <param name="now">The current UTC instant.</param>
    /// <returns><see langword="true"/> when the record is past its expiry.</returns>
    public bool IsExpired(DateTime now) => ExpiresAt <= now;

    /// <summary>
    /// Determines whether a retry is the same request as the stored one.
    /// </summary>
    /// <param name="method">The HTTP method of the retry.</param>
    /// <param name="path">The path of the retry.</param>
    /// <param name="requestHash">The fingerprint of the retry.</param>
    /// <returns><see langword="true"/> when method, path and fingerprint match.</returns>
    public bool Matches(string method, string path, string requestHash) =>
        string.Equals(Method, method, StringComparison.OrdinalIgnoreCase)
        && string.Equals(Path, path, StringComparison.Ordinal)
        && string.Equals(RequestHash, requestHash, StringComparison.Ordinal);

    /// <summary>
    /// Stores the response of the completed request.
    /// </summary>
    /// <param name="status">The HTTP status.</param>
    /// <param name="headers">The headers to replay.</param>
    /// <param name="body">The body.</param>
    public void Complete(int status, IReadOnlyDictionary<string, string> headers, string body)
    {
        ArgumentNullException.ThrowIfNull(headers);
        ArgumentNullException.ThrowIfNull(body);
        ResponseStatus = status;
        ResponseBody = body;
        _responseHeaders.Clear();
        foreach (var header in headers)
        {
            _responseHeaders[header.Key] = header.Value;
        }
    }

    /// <summary>
    /// Swaps the representation of the stored body, so the store can write it encrypted and hand it back readable.
    /// </summary>
    /// <param name="body">The new representation.</param>
    public void ReplaceResponseBody(string? body) => ResponseBody = body;
}

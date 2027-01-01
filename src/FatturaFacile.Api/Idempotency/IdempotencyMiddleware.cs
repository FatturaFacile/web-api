// <copyright file="IdempotencyMiddleware.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Behaviors;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using Microsoft.Net.Http.Headers;

namespace FatturaFacile.Api.Idempotency;

/// <summary>
/// HTTP "Idempotency-Key" support (Laravel "EnforceIdempotency" parity). For an authenticated unsafe request with the
/// header, the first execution stores its response for 24 hours and later executions with the same key replay it with
/// "Idempotent-Replayed: true". Reusing the key for another request is a 422, a concurrent execution a 409. Server
/// errors, exceptions and responses over 1 MiB are not stored, so the client can retry.
/// </summary>
/// <param name="next">The next middleware.</param>
public sealed class IdempotencyMiddleware(RequestDelegate next)
{
    /// <summary>
    /// The request header carrying the key.
    /// </summary>
    public const string HeaderName = "Idempotency-Key";

    /// <summary>
    /// The response header marking a replayed response.
    /// </summary>
    public const string ReplayedHeaderName = "Idempotent-Replayed";

    /// <summary>
    /// The code of an invalid key.
    /// </summary>
    public const string InvalidKey = "idempotency_invalid_key";

    /// <summary>
    /// The code of a key reused for another request.
    /// </summary>
    public const string KeyReused = "idempotency_key_reused";

    /// <summary>
    /// The code of a key whose first execution is still running.
    /// </summary>
    public const string InProgress = "idempotency_in_progress";

    private static readonly string[] ReplayedHeaders = [HeaderNames.ContentType, HeaderNames.Location];

    /// <summary>
    /// Computes the fingerprint of a request: SHA-256 of the method, path, query string and body.
    /// </summary>
    /// <param name="method">The method.</param>
    /// <param name="path">The path.</param>
    /// <param name="query">The query string.</param>
    /// <param name="body">The body.</param>
    /// <returns>The lower-case hexadecimal hash.</returns>
    public static string ComputeHash(string method, string path, string query, string body)
    {
        ArgumentNullException.ThrowIfNull(method);
        ArgumentNullException.ThrowIfNull(path);
        ArgumentNullException.ThrowIfNull(query);
        ArgumentNullException.ThrowIfNull(body);
        var payload = Encoding.UTF8.GetBytes(string.Join('\n', method.ToUpperInvariant(), path, query, body));
        return Convert.ToHexStringLower(SHA256.HashData(payload));
    }

    /// <summary>
    /// Applies the idempotency protocol to the request.
    /// </summary>
    /// <param name="context">The HTTP context.</param>
    /// <param name="store">The idempotency store.</param>
    /// <param name="currentUser">The current user.</param>
    /// <param name="tenantProvider">The tenant provider.</param>
    /// <param name="clock">The clock.</param>
    /// <returns>A task that completes when the request is processed.</returns>
    public Task InvokeAsync(HttpContext context, IIdempotencyStore store, ICurrentUserService currentUser, ITenantProvider tenantProvider, IDateTimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(store);
        ArgumentNullException.ThrowIfNull(currentUser);
        ArgumentNullException.ThrowIfNull(tenantProvider);
        ArgumentNullException.ThrowIfNull(clock);
        return InvokeCoreAsync(context, store, currentUser, tenantProvider, clock);
    }

    private static string Stored(HttpContext context, string body)
    {
        var redactions = context.GetEndpoint()?.Metadata.GetOrderedMetadata<RedactStoredResponseAttribute>() ?? [];
        if (redactions.Count == 0 || context.Response.StatusCode >= StatusCodes.Status300MultipleChoices)
        {
            return body;
        }

        var response = JsonNode.Parse(body);
        if ((response?["data"] ?? response) is JsonObject data)
        {
            foreach (var redaction in redactions.Where(r => data.ContainsKey(r.Property)))
            {
                data[redaction.Property] = null;
            }
        }

        return response?.ToJsonString() ?? string.Empty;
    }

    private static async Task<string> ReadBodyAsync(HttpRequest request)
    {
        request.EnableBuffering();
        using var reader = new StreamReader(request.Body, Encoding.UTF8, detectEncodingFromByteOrderMarks: false, leaveOpen: true);
        var body = await reader.ReadToEndAsync(request.HttpContext.RequestAborted).ConfigureAwait(false);
        request.Body.Position = 0;
        return WithoutBoundary(request.ContentType, body);
    }

    /// <summary>
    /// Removes the multipart boundary from a body: it is drawn anew for every send, so it is not part of what is asked.
    /// </summary>
    /// <param name="contentType">The content type of the request.</param>
    /// <param name="body">The body.</param>
    /// <returns>The body to hash.</returns>
    private static string WithoutBoundary(string? contentType, string body)
    {
        if (!MediaTypeHeaderValue.TryParse(contentType, out var media))
        {
            return body;
        }

        var boundary = HeaderUtilities.RemoveQuotes(media.Boundary).Value;
        return string.IsNullOrEmpty(boundary) ? body : body.Replace(boundary, "boundary", StringComparison.Ordinal);
    }

    private static async Task ReplayAsync(HttpContext context, IdempotencyRecord existing, string method, string path, string hash)
    {
        if (!existing.Matches(method.ToUpperInvariant(), path, hash))
        {
            throw new BusinessRuleViolationException(KeyReused, "The idempotency key was already used for a different operation.");
        }

        if (existing.IsInProgress)
        {
            throw new ConflictException(InProgress, "An operation with this idempotency key is still in progress.");
        }

        var response = context.Response;
        response.StatusCode = existing.ResponseStatus!.Value;
        foreach (var (name, value) in existing.ResponseHeaders)
        {
            response.Headers[name] = value;
        }

        response.Headers[ReplayedHeaderName] = "true";
        if (!string.IsNullOrEmpty(existing.ResponseBody))
        {
            await response.WriteAsync(existing.ResponseBody, context.RequestAborted).ConfigureAwait(false);
        }
    }

    private async Task InvokeCoreAsync(HttpContext context, IIdempotencyStore store, ICurrentUserService currentUser, ITenantProvider tenantProvider, IDateTimeProvider clock)
    {

        string? key = context.Request.Headers[HeaderName];
        if (key is null || RequestMethods.IsSafe(context.Request.Method) || currentUser.UserId is not { } userId
            || context.GetEndpoint()?.Metadata.GetMetadata<NeverStoreRequestAttribute>() is not null)
        {
            await next(context).ConfigureAwait(false);
            return;
        }

        if (string.IsNullOrWhiteSpace(key) || key.Length > IdempotencyDefaults.MaxKeyLength)
        {
            throw new RequestValidationException(InvalidKey, "The idempotency key is not valid.", parameters: null);
        }

        var request = context.Request;
        var path = request.Path.Value ?? "/";
        var hash = ComputeHash(request.Method, path, request.QueryString.Value ?? string.Empty, await ReadBodyAsync(request).ConfigureAwait(false));

        var existing = await store.FindAsync(userId, key, context.RequestAborted).ConfigureAwait(false);
        if (existing?.IsExpired(clock.UtcNow) == true)
        {
            await store.RemoveAsync(existing, context.RequestAborted).ConfigureAwait(false);
            existing = null;
        }

        if (existing is not null)
        {
            await ReplayAsync(context, existing, request.Method, path, hash).ConfigureAwait(false);
            return;
        }

        var record = new IdempotencyRecord(userId, tenantProvider.TenantId, key, request.Method.ToUpperInvariant(), path, hash, clock.UtcNow.Add(IdempotencyDefaults.Lifetime));
        if (!await store.TryBeginAsync(record, context.RequestAborted).ConfigureAwait(false))
        {
            throw new ConflictException(InProgress, "An operation with this idempotency key is still in progress.");
        }

        await ExecuteAndStoreAsync(context, store, record).ConfigureAwait(false);
    }

    private async Task ExecuteAndStoreAsync(HttpContext context, IIdempotencyStore store, IdempotencyRecord record)
    {
        var originalBody = context.Response.Body;
        var buffer = new MemoryStream();
        await using (buffer.ConfigureAwait(false))
        {
            context.Response.Body = buffer;
            try
            {
                await next(context).ConfigureAwait(false);
            }
            catch
            {
                context.Response.Body = originalBody;
                await store.RemoveAsync(record, CancellationToken.None).ConfigureAwait(false);
                throw;
            }

            context.Response.Body = originalBody;
            buffer.Position = 0;
            await buffer.CopyToAsync(originalBody, context.RequestAborted).ConfigureAwait(false);

            if (context.Response.StatusCode < StatusCodes.Status500InternalServerError && buffer.Length <= IdempotencyDefaults.MaxStoredBytes)
            {
                var headers = ReplayedHeaders
                    .Where(context.Response.Headers.ContainsKey)
                    .ToDictionary(name => name, name => context.Response.Headers[name].ToString(), StringComparer.OrdinalIgnoreCase);
                record.Complete(context.Response.StatusCode, headers, Stored(context, Encoding.UTF8.GetString(buffer.ToArray())));
                await store.CompleteAsync(record, CancellationToken.None).ConfigureAwait(false);
            }
            else
            {
                await store.RemoveAsync(record, CancellationToken.None).ConfigureAwait(false);
            }
        }
    }
}

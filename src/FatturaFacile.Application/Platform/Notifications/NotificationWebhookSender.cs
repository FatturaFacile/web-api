// <copyright file="NotificationWebhookSender.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Integrations.Webhooks;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>
/// Posts an HMAC-SHA256 signed event to a webhook through the guarded transport (public https addresses only, checked at
/// connection time, no redirects) and records the answer on the webhook. The caller saves.
/// </summary>
/// <param name="webhooks">The webhooks.</param>
/// <param name="transport">The transport.</param>
/// <param name="protector">The secret protector.</param>
/// <param name="clock">The clock.</param>
public sealed class NotificationWebhookSender(
    IRepository<NotificationWebhook> webhooks,
    IWebhookTransport transport,
    ISecretProtector protector,
    IDateTimeProvider clock)
{
    /// <summary>The header naming the event.</summary>
    public const string EventHeader = "X-FatturaFacile-Event";

    /// <summary>The header of the body signature ("sha256=hex").</summary>
    public const string SignatureHeader = "X-FatturaFacile-Signature";

    private const int MaxExcerpt = 2000;

    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    /// <summary>Posts one event.</summary>
    /// <param name="webhook">The tracked webhook.</param>
    /// <param name="eventKey">The event.</param>
    /// <param name="data">The data of the event.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome.</returns>
    public Task<NotificationWebhookResultDto> SendAsync(NotificationWebhook webhook, string eventKey, IReadOnlyDictionary<string, object?> data, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(webhook);
        ArgumentNullException.ThrowIfNull(eventKey);
        ArgumentNullException.ThrowIfNull(data);
        return SendCoreAsync(webhook, eventKey, data, cancellationToken);
    }

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "An unreadable secret is an outcome of the post.")]
    private async Task<NotificationWebhookResultDto> SendCoreAsync(NotificationWebhook webhook, string eventKey, IReadOnlyDictionary<string, object?> data, CancellationToken cancellationToken)
    {
        var now = new DateTimeOffset(DateTime.SpecifyKind(clock.UtcNow, DateTimeKind.Utc));
        var envelope = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["event"] = eventKey,
            ["timestamp"] = now.ToString("O", CultureInfo.InvariantCulture),
            ["data"] = data,
        };
        var body = JsonSerializer.Serialize(envelope, Json);
        NotificationWebhookResultDto result;
        try
        {
            var secrets = new[] { protector.Unprotect(webhook.ProtectedSecret) };
            var headers = new Dictionary<string, string>(StringComparer.Ordinal)
            {
                [EventHeader] = eventKey,
                [SignatureHeader] = WebhookSigner.PlainHeader(body, secrets),
                [WebhookSigner.SignatureHeader] = WebhookSigner.Header(now.ToUnixTimeSeconds(), body, secrets),
            };
            result = await PostAsync(webhook, body, headers, cancellationToken).ConfigureAwait(false);
        }
        catch (CryptographicException)
        {
            result = new NotificationWebhookResultDto(Ok: false, Status: null, Body: null, "The signing secret cannot be read.");
        }

        var excerpt = result.Body ?? result.Error;
        webhook.LastStatusCode = result.Status ?? 0;
        webhook.LastResponseBody = excerpt is { Length: > MaxExcerpt } ? excerpt[..MaxExcerpt] : excerpt;
        webhook.LastTriggeredAt = now.UtcDateTime;
        webhooks.Update(webhook);
        return result;
    }

    private async Task<NotificationWebhookResultDto> PostAsync(NotificationWebhook webhook, string body, Dictionary<string, string> headers, CancellationToken cancellationToken)
    {
        if (WebhookUrlRules.Problem(webhook.Url, out var url) is { } problem)
        {
            return new NotificationWebhookResultDto(Ok: false, Status: null, Body: null, problem);
        }

        using var limit = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        limit.CancelAfter(TimeSpan.FromSeconds(Math.Max(1, webhook.TimeoutSeconds)));
        try
        {
            var response = await transport.PostAsync(url!, body, headers, limit.Token).ConfigureAwait(false);
            var ok = response.StatusCode is >= 200 and < 300;
            var error = ok ? null : response.Error ?? string.Create(CultureInfo.InvariantCulture, $"HTTP {response.StatusCode}");
            return new NotificationWebhookResultDto(ok, response.StatusCode, response.Excerpt, error);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return new NotificationWebhookResultDto(Ok: false, Status: null, Body: null, "The endpoint did not answer in time.");
        }
    }
}

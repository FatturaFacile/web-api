// <copyright file="WebhookAttemptRunner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using FatturaFacile.Domain.Integrations;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>
/// Sends one attempt of a claimed delivery and decides what happens next. No transaction is open while the receiver is
/// called.
/// </summary>
/// <param name="endpoints">The endpoints.</param>
/// <param name="deliveries">The deliveries.</param>
/// <param name="attempts">The attempts.</param>
/// <param name="gate">The URL checks.</param>
/// <param name="secrets">The secrets.</param>
/// <param name="transport">The transport.</param>
/// <param name="disabler">The disabler.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="time">The clock.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one attempt, injected.")]
public sealed class WebhookAttemptRunner(
    IRepository<WebhookEndpoint> endpoints,
    IRepository<WebhookDelivery> deliveries,
    IRepository<WebhookDeliveryAttempt> attempts,
    WebhookEndpointGate gate,
    WebhookSecrets secrets,
    IWebhookTransport transport,
    WebhookEndpointDisabler disabler,
    IUnitOfWork unitOfWork,
    TimeProvider time)
{
    private const string UserAgent = "FatturaFacile-Webhooks/1.0";

    private const int SuccessFrom = 200;

    private const int RedirectFrom = 300;

    private const int RedirectTo = 400;

    /// <summary>Sends an attempt and saves its outcome.</summary>
    /// <param name="endpoint">The endpoint.</param>
    /// <param name="delivery">The claimed delivery.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>A task.</returns>
    public Task RunAsync(WebhookEndpoint endpoint, WebhookDelivery delivery, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(endpoint);
        ArgumentNullException.ThrowIfNull(delivery);
        return RunCoreAsync(endpoint, delivery, cancellationToken);
    }

    private static string? Describe(WebhookResponse response, bool succeeded) => (succeeded, response.StatusCode) switch
    {
        (true, _) => null,
        (false, null) => response.Error,
        (false, >= RedirectFrom and < RedirectTo) => string.Create(CultureInfo.InvariantCulture, $"The endpoint answered with a redirect (HTTP {response.StatusCode}); redirects are not followed."),
        _ => string.Create(CultureInfo.InvariantCulture, $"The endpoint answered HTTP {response.StatusCode}."),
    };

    private static void Schedule(WebhookDelivery delivery, bool succeeded, DateTime now)
    {
        delivery.NextAttemptAt = null;
        if (succeeded)
        {
            delivery.Status = WebhookDeliveryStatuses.Succeeded;
            delivery.DeliveredAt = now;
        }
        else if (delivery.IsTest || delivery.Attempts >= WebhookPolicy.MaxAttempts)
        {
            delivery.Status = WebhookDeliveryStatuses.Dead;
        }
        else
        {
            var backoff = WebhookPolicy.BackoffSeconds(delivery.Attempts);
            delivery.Status = WebhookDeliveryStatuses.Retrying;
            delivery.NextAttemptAt = now.AddSeconds(backoff + RandomNumberGenerator.GetInt32((backoff / 10) + 1));
        }
    }

    private async Task RunCoreAsync(WebhookEndpoint endpoint, WebhookDelivery delivery, CancellationToken cancellationToken)
    {
        var response = await SendAsync(endpoint, delivery, cancellationToken).ConfigureAwait(false);
        var succeeded = response.StatusCode is >= SuccessFrom and < RedirectFrom;
        var error = Describe(response, succeeded);
        var now = time.GetUtcNow().UtcDateTime;

        delivery.Attempts++;
        delivery.LastResponseCode = response.StatusCode;
        delivery.LastDurationMs = response.DurationMs;
        delivery.LastError = error;
        delivery.ClaimedAt = null;
        Schedule(delivery, succeeded, now);
        deliveries.Update(delivery);

        var attempt = new WebhookDeliveryAttempt
        {
            WebhookDeliveryId = delivery.Id,
            AttemptNumber = delivery.Attempts,
            Succeeded = succeeded,
            ResponseCode = response.StatusCode,
            DurationMs = response.DurationMs,
            Error = error,
            ResponseExcerpt = response.Excerpt,
        };
        attempt.AssignTenant(delivery.TenantId);
        await attempts.AddAsync(attempt, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        if (!delivery.IsTest)
        {
            await CountAsync(endpoint.Id, succeeded, now, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task<WebhookResponse> SendAsync(WebhookEndpoint endpoint, WebhookDelivery delivery, CancellationToken cancellationToken)
    {
        // DNS can change after the endpoint was saved, so the URL is checked again; the transport checks the address it connects to.
        var problem = await gate.UrlProblemAsync(endpoint.Url, cancellationToken).ConfigureAwait(false);
        if (problem is not null)
        {
            return new WebhookResponse(StatusCode: null, Excerpt: null, "Blocked: " + problem, DurationMs: 0);
        }

        var timestamp = time.GetUtcNow().ToUnixTimeSeconds();
        var signing = secrets.SigningSecrets(endpoint);
        var unix = timestamp.ToString(CultureInfo.InvariantCulture);
        var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["User-Agent"] = UserAgent,
            ["X-FF-Webhook-Id"] = delivery.IdempotencyKey,
            ["X-FF-Webhook-Event"] = delivery.EventName,
            ["X-FF-Webhook-Version"] = delivery.PayloadVersion,
            [WebhookSigner.SignatureHeader] = WebhookSigner.Header(timestamp, delivery.Payload, signing),
            [WebhookSigner.PlainSignatureHeader] = WebhookSigner.PlainHeader(delivery.Payload, signing),
            ["X-Webhook-Timestamp"] = unix,
            ["X-Webhook-Event"] = delivery.EventName,
            ["X-Webhook-Delivery-Id"] = delivery.Id.ToString("D"),
        };
        return await transport.PostAsync(new Uri(endpoint.Url), delivery.Payload, headers, cancellationToken).ConfigureAwait(false);
    }

    private async Task CountAsync(Guid endpointId, bool succeeded, DateTime now, CancellationToken cancellationToken)
    {
        // Read after the call, so that a change made by a user in the meantime is not overwritten.
        var endpoint = await endpoints.GetByIdAsync(endpointId, cancellationToken).ConfigureAwait(false);
        if (endpoint is null)
        {
            return;
        }

        if (succeeded)
        {
            endpoint.ConsecutiveFailures = 0;
            endpoint.LastSuccessAt = now;
        }
        else
        {
            endpoint.ConsecutiveFailures++;
            endpoint.LastFailureAt = now;
        }

        endpoints.Update(endpoint);
        if (endpoint.ConsecutiveFailures >= WebhookPolicy.AutoDisableAfterFailures
            && string.Equals(endpoint.Status, WebhookEndpointStatuses.Active, StringComparison.Ordinal))
        {
            var reason = string.Create(CultureInfo.InvariantCulture, $"Disabled automatically after {endpoint.ConsecutiveFailures} consecutive failed deliveries.");
            await disabler.DisableAsync(endpoint, reason, "INTEGRATIONS_WEBHOOK_ENDPOINT_AUTO_DISABLED", cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}

// <copyright file="GetWebhookEventsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>Handles <see cref="GetWebhookEventsQuery"/>.</summary>
public sealed class GetWebhookEventsQueryHandler : IRequestHandler<GetWebhookEventsQuery, WebhookEventsDto>
{
    /// <inheritdoc/>
    public Task<WebhookEventsDto> Handle(GetWebhookEventsQuery request, CancellationToken cancellationToken) =>
        Task.FromResult(new WebhookEventsDto(
            new WebhookRetentionDto(WebhookPolicy.SucceededRetentionDays, WebhookPolicy.DeadRetentionDays, WebhookPolicy.TestRetentionDays),
            [WebhookPolicy.PayloadVersion],
            WebhookPolicy.PayloadVersion,
            new WebhookSignatureDto(
                WebhookSigner.SignatureHeader,
                "t=<unix timestamp>,v1=<hex hmac-sha256>[,v1=<hex>]",
                "<t>.<raw request body>",
                "HMAC-SHA256, key = the signing secret of the endpoint, hex encoded",
                WebhookPolicy.SignatureToleranceSeconds,
                WebhookSigner.PlainSignatureHeader),
            WebhookEventCatalog.All));
}

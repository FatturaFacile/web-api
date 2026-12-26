// <copyright file="WebhookDeliveryReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Domain.Integrations;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>Builds the detailed view of a delivery.</summary>
/// <param name="attempts">The attempts.</param>
/// <param name="mapper">The mapper.</param>
public sealed class WebhookDeliveryReader(IRepository<WebhookDeliveryAttempt> attempts, IMapper mapper)
{
    /// <summary>Adds the payload and the attempts.</summary>
    /// <param name="delivery">The delivery.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The view.</returns>
    public Task<WebhookDeliveryDto> DetailAsync(WebhookDelivery delivery, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(delivery);
        return DetailCoreAsync(delivery, cancellationToken);
    }

    private async Task<WebhookDeliveryDto> DetailCoreAsync(WebhookDelivery delivery, CancellationToken cancellationToken)
    {
        var log = await attempts.ListAsync(a => a.WebhookDeliveryId == delivery.Id, cancellationToken).ConfigureAwait(false);
        using var document = JsonDocument.Parse(delivery.Payload);
        return mapper.Map<WebhookDeliveryDto>(delivery) with
        {
            Payload = document.RootElement.Clone(),
            AttemptLog = [.. log.OrderBy(a => a.CreatedAt).ThenBy(a => a.AttemptNumber).Select(mapper.Map<WebhookAttemptDto>)],
        };
    }
}

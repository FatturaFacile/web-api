// <copyright file="RotateWebhookSecretCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>Gives an endpoint a new signing secret.</summary>
/// <param name="OverlapHours">The hours the previous secret keeps signing.</param>
public sealed record RotateWebhookSecretCommand(int? OverlapHours) : ICommand<WebhookEndpointDto>, ITransactionalRequest
{
    /// <summary>Gets the endpoint, taken from the route.</summary>
    public Guid Id { get; init; }
}

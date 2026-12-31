// <copyright file="DisableWebhookEndpointCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>Disables an endpoint.</summary>
/// <param name="Id">The endpoint.</param>
public sealed record DisableWebhookEndpointCommand(Guid Id) : ICommand<WebhookEndpointDto>, ITransactionalRequest;

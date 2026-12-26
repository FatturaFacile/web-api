// <copyright file="EnableWebhookEndpointCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>Enables an endpoint and resets its failures.</summary>
/// <param name="Id">The endpoint.</param>
public sealed record EnableWebhookEndpointCommand(Guid Id) : ICommand<WebhookEndpointDto>, ITransactionalRequest;

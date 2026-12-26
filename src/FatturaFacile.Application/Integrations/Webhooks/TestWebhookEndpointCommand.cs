// <copyright file="TestWebhookEndpointCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>
/// Sends a ping at once, a single time, also to a disabled endpoint. Not transactional: no transaction is held while the
/// receiver is called.
/// </summary>
/// <param name="Id">The endpoint.</param>
public sealed record TestWebhookEndpointCommand(Guid Id) : ICommand<WebhookDeliveryDto>;

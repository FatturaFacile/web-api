// <copyright file="RedeliverWebhookCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>Sends a finished delivery again, with the same idempotency key.</summary>
/// <param name="Id">The delivery.</param>
public sealed record RedeliverWebhookCommand(Guid Id) : ICommand<WebhookDeliveryDto>, ITransactionalRequest;

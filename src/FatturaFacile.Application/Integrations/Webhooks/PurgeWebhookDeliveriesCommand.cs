// <copyright file="PurgeWebhookDeliveriesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>Removes the deliveries of the tenant that are older than the retention.</summary>
public sealed record PurgeWebhookDeliveriesCommand : ICommand<int>, ITransactionalRequest;

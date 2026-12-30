// <copyright file="DeleteWebhookEndpointCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>Deletes an endpoint and its delivery log.</summary>
/// <param name="Id">The endpoint.</param>
public sealed record DeleteWebhookEndpointCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;

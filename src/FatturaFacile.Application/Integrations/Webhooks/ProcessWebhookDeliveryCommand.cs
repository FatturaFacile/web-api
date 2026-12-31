// <copyright file="ProcessWebhookDeliveryCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>Sends one attempt of a due delivery, if this worker wins the claim.</summary>
/// <param name="Id">The delivery.</param>
public sealed record ProcessWebhookDeliveryCommand(Guid Id) : ICommand<bool>;

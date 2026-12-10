// <copyright file="ProcessEcommerceWebhookCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ecommerce.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ecommerce.Webhooks;

/// <summary>
/// Handles a delivery of the public webhook of a channel: it is processed only when the platform signature matches
/// the secret of the channel.
/// </summary>
/// <param name="ChannelId">The channel in the address of the webhook.</param>
/// <param name="Call">The delivery.</param>
public sealed record ProcessEcommerceWebhookCommand(Guid ChannelId, EcommerceWebhookCall Call) : ICommand<WebhookResultDto>;

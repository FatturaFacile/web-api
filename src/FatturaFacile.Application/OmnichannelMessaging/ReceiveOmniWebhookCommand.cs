// <copyright file="ReceiveOmniWebhookCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>A callback of a provider. It carries no user session: the signature of the provider authenticates it.</summary>
/// <param name="Channel">The channel family of the address: whatsapp, telegram or sms.</param>
/// <param name="AccountId">The account of the address.</param>
/// <param name="Call">The callback.</param>
public sealed record ReceiveOmniWebhookCommand(string Channel, Guid AccountId, OmniWebhookCall Call) : IRequest<OmniWebhookResult>;

// <copyright file="TestOmniAccountCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Checks the credentials of an account and, for Telegram, registers the callback on request.</summary>
/// <param name="Id">The account.</param>
/// <param name="RegisterWebhook">Whether to point the bot at the callback address.</param>
/// <param name="CallbackBase">The public address of the API.</param>
public sealed record TestOmniAccountCommand(Guid Id, bool RegisterWebhook, Uri CallbackBase) : IRequest<OmniProbeResult>;

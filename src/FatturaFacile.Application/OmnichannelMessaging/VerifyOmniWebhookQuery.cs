// <copyright file="VerifyOmniWebhookQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>The subscription check of Meta.</summary>
/// <param name="AccountId">The account.</param>
/// <param name="Mode">"hub.mode".</param>
/// <param name="Token">"hub.verify_token".</param>
public sealed record VerifyOmniWebhookQuery(Guid AccountId, string? Mode, string? Token) : IRequest<bool>;

// <copyright file="OmniConnectionBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.OmnichannelMessaging;

/// <summary>The options of a connection test.</summary>
/// <param name="RegisterWebhook">Whether to point a Telegram bot at the callback address.</param>
public sealed record OmniConnectionBody(bool? RegisterWebhook);

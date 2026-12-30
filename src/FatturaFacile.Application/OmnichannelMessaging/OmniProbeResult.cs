// <copyright file="OmniProbeResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>The outcome of a provider check.</summary>
/// <param name="Ok">Whether the provider accepted.</param>
/// <param name="Error">The reason of a refusal.</param>
/// <param name="Username">The bot user name Telegram reports.</param>
public sealed record OmniProbeResult(bool Ok, string? Error = null, string? Username = null);

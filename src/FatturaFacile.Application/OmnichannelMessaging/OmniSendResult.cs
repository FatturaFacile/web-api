// <copyright file="OmniSendResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>The outcome of a send.</summary>
/// <param name="Ok">Whether the provider accepted.</param>
/// <param name="ExternalMessageId">The identifier at the provider.</param>
/// <param name="Error">The reason of a refusal, without secrets.</param>
public sealed record OmniSendResult(bool Ok, string? ExternalMessageId = null, string? Error = null);

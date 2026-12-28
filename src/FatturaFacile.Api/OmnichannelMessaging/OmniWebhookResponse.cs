// <copyright file="OmniWebhookResponse.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.OmnichannelMessaging;

/// <summary>The answer to a provider callback.</summary>
/// <param name="Processed">The number of events that changed something.</param>
/// <param name="Duplicate">Whether the callback had been received before.</param>
public sealed record OmniWebhookResponse(int Processed, bool Duplicate);

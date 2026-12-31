// <copyright file="OmniWebhookResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>The result of a provider callback.</summary>
/// <param name="Outcome">One of <see cref="OmniWebhookOutcomes"/>.</param>
/// <param name="Processed">The number of events that changed something.</param>
/// <param name="Duplicate">Whether this body had been received before.</param>
public sealed record OmniWebhookResult(string Outcome, int Processed = 0, bool Duplicate = false);

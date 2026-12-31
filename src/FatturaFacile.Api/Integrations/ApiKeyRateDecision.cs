// <copyright file="ApiKeyRateDecision.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Integrations;

/// <summary>The outcome of a rate limit check.</summary>
/// <param name="IsAllowed">Whether the request may run.</param>
/// <param name="Limit">The limit that applies.</param>
/// <param name="Remaining">The requests left in the window of the key.</param>
/// <param name="RetryAfterSeconds">The seconds to wait when refused.</param>
public sealed record ApiKeyRateDecision(bool IsAllowed, int Limit, long Remaining, int RetryAfterSeconds);

// <copyright file="WebhookResponse.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>The outcome of a post.</summary>
/// <param name="StatusCode">The status code, when the server answered.</param>
/// <param name="Excerpt">The start of the answer.</param>
/// <param name="Error">Why there was no answer.</param>
/// <param name="DurationMs">The duration.</param>
public sealed record WebhookResponse(int? StatusCode, string? Excerpt, string? Error, int DurationMs);

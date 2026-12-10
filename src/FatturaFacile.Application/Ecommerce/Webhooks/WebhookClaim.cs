// <copyright file="WebhookClaim.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ecommerce.Webhooks;

/// <summary>
/// The outcome of claiming a webhook delivery.
/// </summary>
/// <param name="Status">One of <see cref="WebhookClaimStatuses"/>.</param>
/// <param name="Keys">The keys that were claimed, to release when processing fails.</param>
public sealed record WebhookClaim(string Status, IReadOnlyList<string> Keys);

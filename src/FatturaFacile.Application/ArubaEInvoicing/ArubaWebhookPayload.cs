// <copyright file="ArubaWebhookPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>The fields of a call of the webhook, checked after the secret of the call is known to be right.</summary>
/// <param name="Endpoint">The endpoint, see <see cref="Domain.ArubaEInvoicing.ArubaWebhookEndpoints"/>.</param>
/// <param name="Fields">The fields of the body, as text; a field Aruba sent as null is present with a null value.</param>
public sealed record ArubaWebhookPayload(string Endpoint, IReadOnlyDictionary<string, string?> Fields);

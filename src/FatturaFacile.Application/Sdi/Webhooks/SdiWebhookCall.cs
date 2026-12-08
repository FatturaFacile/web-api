// <copyright file="SdiWebhookCall.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sdi.Webhooks;

/// <summary>
/// What a provider webhook call carries to prove where it comes from. The payload itself is never trusted or parsed.
/// </summary>
/// <param name="Token">The "token" query value.</param>
/// <param name="BearerToken">The bearer token of the "Authorization" header.</param>
/// <param name="Signature">The "Invoicetronic-Signature" header.</param>
/// <param name="Body">The raw body.</param>
public sealed record SdiWebhookCall(string? Token, string? BearerToken, string? Signature, ReadOnlyMemory<byte> Body);

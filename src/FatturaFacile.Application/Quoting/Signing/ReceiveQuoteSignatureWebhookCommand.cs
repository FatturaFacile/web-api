// <copyright file="ReceiveQuoteSignatureWebhookCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quoting.Signing;

/// <summary>
/// The callback of the trust service provider when the customer completed the ceremony of an advanced or qualified signature
/// (Laravel "CompleteQuoteSignatureHandler::handleWebhook"); it is authenticated by the HMAC-SHA256 of the raw body.
/// </summary>
/// <param name="Reference">The reference of the provider the callback is about.</param>
/// <param name="Payload">The raw body.</param>
/// <param name="Signature">The signature of the raw body, from the "X-Signature" header.</param>
/// <param name="IpAddress">The address the callback came from.</param>
public sealed record ReceiveQuoteSignatureWebhookCommand(string Reference, string Payload, string Signature, string? IpAddress) : ICommand<QuoteSignatureSummaryDto>;

// <copyright file="InitiateQuoteSignatureCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quoting.Signing;

/// <summary>
/// Starts the signature of a proposal: the one-time code is sent, or the customer is sent to the ceremony of the trust service
/// provider (Laravel "InitiateQuoteSignatureCommand").
/// </summary>
/// <param name="Token">The token of the link.</param>
/// <param name="Session">The session opened with the PIN, if any.</param>
/// <param name="SignerName">The name of the signer.</param>
/// <param name="SignerRole">The role of the signer.</param>
/// <param name="SignerEmail">The email of the signer; the one of the quote when empty.</param>
/// <param name="SignerPhone">The phone of the signer; the one of the quote when empty.</param>
/// <param name="OtpChannel">The channel of the one-time code: "email" (the default) or "sms".</param>
/// <param name="Consent">Whether the signer accepted to sign electronically.</param>
/// <param name="IpAddress">The address of the signer.</param>
/// <param name="UserAgent">The browser of the signer.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The command carries the data of the signer as the public form sends it.")]
public sealed record InitiateQuoteSignatureCommand(
    string? Token,
    string? Session,
    string? SignerName,
    string? SignerRole,
    string? SignerEmail,
    string? SignerPhone,
    string? OtpChannel,
    bool? Consent,
    string? IpAddress,
    string? UserAgent) : ICommand<QuoteSignatureStepDto>;

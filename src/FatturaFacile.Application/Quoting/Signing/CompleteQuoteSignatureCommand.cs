// <copyright file="CompleteQuoteSignatureCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quoting.Signing;

/// <summary>
/// Confirms the one-time code of a signature: the proposal is accepted and the signed proposal and the audit certificate are
/// written (Laravel "CompleteQuoteSignatureCommand").
/// </summary>
/// <param name="Token">The token of the link.</param>
/// <param name="Session">The session opened with the PIN, if any.</param>
/// <param name="EnvelopeId">The envelope of the signature.</param>
/// <param name="Otp">The six digit one-time code.</param>
/// <param name="IpAddress">The address of the signer.</param>
/// <param name="UserAgent">The browser of the signer.</param>
public sealed record CompleteQuoteSignatureCommand(string? Token, string? Session, string? EnvelopeId, string? Otp, string? IpAddress, string? UserAgent) : ICommand<QuoteSignatureSummaryDto>;

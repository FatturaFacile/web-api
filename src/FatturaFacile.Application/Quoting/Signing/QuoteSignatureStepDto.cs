// <copyright file="QuoteSignatureStepDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quoting.Signing;

/// <summary>
/// What the customer must do after starting a signature: type the one-time code that was sent, or go through the ceremony of the
/// trust service provider.
/// </summary>
/// <param name="EnvelopeId">The envelope of the signature.</param>
/// <param name="OtpSent">Whether a one-time code was sent.</param>
/// <param name="Channel">The channel the code was sent through: "email" or "sms".</param>
/// <param name="ExpiresAt">When the code expires.</param>
/// <param name="RedirectUrl">The address of the ceremony of the provider, when it is configured.</param>
/// <param name="ProviderReference">The reference of the provider.</param>
public sealed record QuoteSignatureStepDto(Guid EnvelopeId, bool? OtpSent, string? Channel, DateTime? ExpiresAt, Uri? RedirectUrl, string? ProviderReference);

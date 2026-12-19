// <copyright file="PublicSigningPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ElectronicSignature;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Builds the signing page of a recipient.</summary>
public static class PublicSigningPresenter
{
    private const int PhoneHeadLength = 4;
    private const int PhoneTailLength = 2;

    /// <summary>Builds the page.</summary>
    /// <param name="link">The signing link.</param>
    /// <returns>The page.</returns>
    public static PublicSigningDto Build(SigningLink link)
    {
        ArgumentNullException.ThrowIfNull(link);
        var envelope = link.Envelope;
        var recipient = link.Recipient;
        var open = SignatureEnvelopeStatuses.IsOpen(envelope.Status);
        var envelopePart = new PublicSigningEnvelopeDto
        {
            Title = envelope.Title,
            Message = envelope.Message,
            Status = envelope.Status,
            RequiredLevel = envelope.RequiredLevel,
            Jurisdiction = envelope.Jurisdiction,
            Provider = envelope.Provider,
            DocumentFormat = envelope.DocumentFormat,
            Locale = envelope.Locale,
            ExpiresAt = envelope.ExpiresAt,
            VerificationCode = envelope.VerificationCode,
            Sandbox = SignatureJson.ReadMetadata(envelope.MetadataJson).Sandbox,
        };
        var recipientPart = new PublicSigningRecipientDto
        {
            FullName = recipient.FullName,
            Role = recipient.Role,
            Status = recipient.Status,
            AuthMethod = recipient.AuthMethod,
            PhoneHint = PhoneHint(recipient.Phone),
            SignatureBox = SignatureJson.ReadBox(recipient.SignatureBoxJson),
            SignedAt = recipient.SignedAt,
            CanSign = open && SignatureRecipientStatuses.CanAct(recipient.Status),
            RequiresIdentityDocument = string.Equals(envelope.Provider, SignatureProviders.Native, StringComparison.Ordinal)
                && string.Equals(envelope.RequiredLevel, SignatureLevels.Fea, StringComparison.Ordinal),
        };
        var consents = new PublicSigningConsentsDto("signatures.consent.terms", $"signatures.consent.legal.{envelope.RequiredLevel}.{envelope.Jurisdiction}");
        var canDownload = string.Equals(envelope.Status, SignatureEnvelopeStatuses.Completed, StringComparison.Ordinal)
            && string.Equals(recipient.Status, SignatureRecipientStatuses.HasSigned, StringComparison.Ordinal);
        return new PublicSigningDto(envelopePart, recipientPart, consents, canDownload);
    }

    /// <summary>Hides the middle of a mobile number.</summary>
    /// <param name="phone">The number.</param>
    /// <returns>The first four characters, one dot for each hidden one and the last two; <see langword="null"/> without a number.</returns>
    public static string? PhoneHint(string? phone)
    {
        if (string.IsNullOrEmpty(phone))
        {
            return null;
        }

        var head = phone[..Math.Min(PhoneHeadLength, phone.Length)];
        var tail = phone.Length > PhoneHeadLength ? phone[Math.Max(PhoneHeadLength, phone.Length - PhoneTailLength)..] : string.Empty;
        return head + new string('•', Math.Max(0, phone.Length - PhoneHeadLength - PhoneTailLength)) + tail;
    }
}

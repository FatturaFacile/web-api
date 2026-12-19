// <copyright file="PublicSigningDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>The signing page of a recipient.</summary>
/// <param name="Envelope">What is asked.</param>
/// <param name="Recipient">Who is asked.</param>
/// <param name="Consents">The consents to give.</param>
/// <param name="CanDownloadSigned">Whether the signed document may be downloaded.</param>
public sealed record PublicSigningDto(
    PublicSigningEnvelopeDto Envelope,
    PublicSigningRecipientDto Recipient,
    PublicSigningConsentsDto Consents,
    bool CanDownloadSigned);

// <copyright file="SignatureRecipientInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>A recipient of an envelope that is created.</summary>
/// <param name="FullName">The full name.</param>
/// <param name="Email">The e-mail address.</param>
/// <param name="Phone">The mobile number in international format.</param>
/// <param name="Role">The role, SIGNER by default.</param>
/// <param name="SigningOrder">The turn to sign.</param>
/// <param name="AuthMethod">The identity check, email_link by default.</param>
/// <param name="Identity">The identity data the sender knows.</param>
/// <param name="SignatureBox">The box where the signature is drawn.</param>
public sealed record SignatureRecipientInput(
    string? FullName,
    string? Email,
    string? Phone,
    string? Role,
    int? SigningOrder,
    string? AuthMethod,
    SignatureIdentityInput? Identity,
    SignatureBox? SignatureBox);

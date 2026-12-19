// <copyright file="SignatureRecipientDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>A recipient of a signature envelope.</summary>
public sealed class SignatureRecipientDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the turn to sign.</summary>
    public int SigningOrder { get; init; }

    /// <summary>Gets the role.</summary>
    public string Role { get; init; } = string.Empty;

    /// <summary>Gets the full name.</summary>
    public string FullName { get; init; } = string.Empty;

    /// <summary>Gets the e-mail address.</summary>
    public string Email { get; init; } = string.Empty;

    /// <summary>Gets the mobile number.</summary>
    public string? Phone { get; init; }

    /// <summary>Gets the identity check.</summary>
    public string AuthMethod { get; init; } = string.Empty;

    /// <summary>Gets the box where the signature is drawn.</summary>
    public SignatureBox? SignatureBox { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets when the recipient was notified.</summary>
    public DateTime? NotifiedAt { get; init; }

    /// <summary>Gets when the recipient opened the document.</summary>
    public DateTime? ViewedAt { get; init; }

    /// <summary>Gets when the recipient signed.</summary>
    public DateTime? SignedAt { get; init; }

    /// <summary>Gets when the recipient declined.</summary>
    public DateTime? DeclinedAt { get; init; }

    /// <summary>Gets why the recipient declined.</summary>
    public string? DeclineReason { get; init; }

    /// <summary>Gets how the recipient signed.</summary>
    public string? SignatureMethod { get; init; }

    /// <summary>Gets the serial of the certificate of the signature.</summary>
    public string? CertificateSerial { get; init; }
}

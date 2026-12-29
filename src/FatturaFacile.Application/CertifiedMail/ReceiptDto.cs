// <copyright file="ReceiptDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// A receipt of a message.
/// </summary>
public sealed class ReceiptDto
{
    /// <summary>Gets or sets the identifier.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the type.</summary>
    public string ReceiptType { get; set; } = string.Empty;

    /// <summary>Gets or sets the issue.</summary>
    public DateTime? IssuedAt { get; set; }

    /// <summary>Gets or sets the provider identifier.</summary>
    public string? Identifier { get; set; }

    /// <summary>Gets or sets the error code.</summary>
    public string? ErrorCode { get; set; }

    /// <summary>Gets or sets the delivery mode.</summary>
    public string? DeliveryMode { get; set; }

    /// <summary>Gets or sets the issuer.</summary>
    public string? Issuer { get; set; }

    /// <summary>Gets or sets the proof token.</summary>
    public string? ProofToken { get; set; }

    /// <summary>Gets or sets the signature verdict.</summary>
    public string SignatureStatus { get; set; } = string.Empty;
}

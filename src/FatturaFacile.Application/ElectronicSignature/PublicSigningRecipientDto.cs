// <copyright file="PublicSigningRecipientDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>What the signing page tells the holder of the link about themselves.</summary>
public sealed class PublicSigningRecipientDto
{
    /// <summary>Gets the full name.</summary>
    public string FullName { get; init; } = string.Empty;

    /// <summary>Gets the role.</summary>
    public string Role { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the identity check.</summary>
    public string AuthMethod { get; init; } = string.Empty;

    /// <summary>Gets the mobile number with the middle hidden.</summary>
    public string? PhoneHint { get; init; }

    /// <summary>Gets the box where the signature is drawn.</summary>
    public SignatureBox? SignatureBox { get; init; }

    /// <summary>Gets when the recipient signed.</summary>
    public DateTime? SignedAt { get; init; }

    /// <summary>Gets a value indicating whether the recipient may sign now.</summary>
    public bool CanSign { get; init; }

    /// <summary>Gets a value indicating whether an identity document has to be given.</summary>
    public bool RequiresIdentityDocument { get; init; }
}

// <copyright file="PublicSigningEnvelopeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>What the signing page tells about the envelope.</summary>
public sealed class PublicSigningEnvelopeDto
{
    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the message of the sender.</summary>
    public string? Message { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the tier required.</summary>
    public string RequiredLevel { get; init; } = string.Empty;

    /// <summary>Gets the legal framework.</summary>
    public string Jurisdiction { get; init; } = string.Empty;

    /// <summary>Gets the engine.</summary>
    public string Provider { get; init; } = string.Empty;

    /// <summary>Gets the document format.</summary>
    public string DocumentFormat { get; init; } = string.Empty;

    /// <summary>Gets the language.</summary>
    public string Locale { get; init; } = string.Empty;

    /// <summary>Gets when the link expires.</summary>
    public DateTime? ExpiresAt { get; init; }

    /// <summary>Gets the public verification code.</summary>
    public string VerificationCode { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the signatures are test signatures.</summary>
    public bool Sandbox { get; init; }
}

// <copyright file="SignatureEnvelopeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>A signature envelope with its recipients.</summary>
public sealed class SignatureEnvelopeDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the kind of business document.</summary>
    public string SignableType { get; init; } = string.Empty;

    /// <summary>Gets the business document.</summary>
    public Guid? SignableId { get; init; }

    /// <summary>Gets the public verification code.</summary>
    public string VerificationCode { get; init; } = string.Empty;

    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the subject of the mails.</summary>
    public string? Subject { get; init; }

    /// <summary>Gets the message to the recipients.</summary>
    public string? Message { get; init; }

    /// <summary>Gets the tier required.</summary>
    public string RequiredLevel { get; init; } = string.Empty;

    /// <summary>Gets the legal framework.</summary>
    public string Jurisdiction { get; init; } = string.Empty;

    /// <summary>Gets the routing.</summary>
    public string RoutingMode { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the provider configuration.</summary>
    public Guid? ProviderConfigId { get; init; }

    /// <summary>Gets the engine.</summary>
    public string Provider { get; init; } = string.Empty;

    /// <summary>Gets the language.</summary>
    public string Locale { get; init; } = string.Empty;

    /// <summary>Gets the document format.</summary>
    public string DocumentFormat { get; init; } = string.Empty;

    /// <summary>Gets the name of the file.</summary>
    public string? FileName { get; init; }

    /// <summary>Gets the SHA-256 of the original document.</summary>
    public string? OriginalSha256 { get; init; }

    /// <summary>Gets the SHA-256 of the signed document.</summary>
    public string? SignedSha256 { get; init; }

    /// <summary>Gets a value indicating whether the signed document exists.</summary>
    public bool HasSignedDocument { get; init; }

    /// <summary>Gets a value indicating whether the signatures are test signatures.</summary>
    public bool Sandbox { get; init; }

    /// <summary>Gets when the envelope was sent.</summary>
    public DateTime? SentAt { get; init; }

    /// <summary>Gets when the links expire.</summary>
    public DateTime? ExpiresAt { get; init; }

    /// <summary>Gets when everyone had signed.</summary>
    public DateTime? CompletedAt { get; init; }

    /// <summary>Gets when the envelope was created.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets or sets the recipients.</summary>
    public IReadOnlyList<SignatureRecipientDto> Recipients { get; set; } = [];
}

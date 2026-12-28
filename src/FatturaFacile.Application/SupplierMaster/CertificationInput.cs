// <copyright file="CertificationInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>The body of a certificate; on update, omitted fields are kept.</summary>
public sealed record CertificationInput
{
    /// <summary>Gets the type.</summary>
    public string? DocumentType { get; init; }

    /// <summary>Gets the number.</summary>
    public string? CertificateNumber { get; init; }

    /// <summary>Gets the issuer.</summary>
    public string? IssuingAuthority { get; init; }

    /// <summary>Gets the country.</summary>
    public string? CountryCode { get; init; }

    /// <summary>Gets the issue day.</summary>
    public DateOnly? IssuedAt { get; init; }

    /// <summary>Gets the expiry day.</summary>
    public DateOnly? ExpiresAt { get; init; }

    /// <summary>Gets whether it is mandatory.</summary>
    public bool? IsMandatory { get; init; }

    /// <summary>Gets whether an invalid copy blocks.</summary>
    public bool? IsBlocking { get; init; }

    /// <summary>Gets the attachment.</summary>
    public Guid? AttachmentId { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }
}

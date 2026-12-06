// <copyright file="DocumentTemplateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Settings.DocumentTemplates;

/// <summary>
/// A document template as exposed by the API (the stored attributes, Laravel "DocumentTemplate" model).
/// </summary>
public sealed record DocumentTemplateDto
{
    /// <summary>
    /// Gets the template identifier.
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; init; }

    /// <summary>
    /// Gets the document type the template brands.
    /// </summary>
    public string DocumentType { get; init; } = string.Empty;

    /// <summary>
    /// Gets the logo as a "data:" URI.
    /// </summary>
    public string? LogoDataUri { get; init; }

    /// <summary>
    /// Gets the primary colour.
    /// </summary>
    public string? PrimaryColor { get; init; }

    /// <summary>
    /// Gets the secondary colour.
    /// </summary>
    public string? SecondaryColor { get; init; }

    /// <summary>
    /// Gets the footer text.
    /// </summary>
    public string? FooterText { get; init; }

    /// <summary>
    /// Gets the creation instant.
    /// </summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>
    /// Gets the last update instant.
    /// </summary>
    public DateTime? UpdatedAt { get; init; }
}

// <copyright file="SaveDocumentTemplateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Settings.DocumentTemplates;

/// <summary>
/// Creates or updates the template of a document type ("PUT /api/v1/settings/document-templates/{type}"). Only the
/// supplied fields change; an explicit null clears a field.
/// </summary>
/// <param name="DocumentType">The document type.</param>
public sealed record SaveDocumentTemplateCommand(string DocumentType) : ICommand<DocumentTemplateDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the base64 logo (PNG or JPEG).
    /// </summary>
    public Optional<string?> LogoBase64 { get; init; }

    /// <summary>
    /// Gets the primary colour.
    /// </summary>
    public Optional<string?> PrimaryColor { get; init; }

    /// <summary>
    /// Gets the secondary colour.
    /// </summary>
    public Optional<string?> SecondaryColor { get; init; }

    /// <summary>
    /// Gets the footer text.
    /// </summary>
    public Optional<string?> FooterText { get; init; }
}

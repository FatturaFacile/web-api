// <copyright file="SupplierDocumentInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// The body of the registration of a supplier document as the client sent it (Laravel "StoreSupplierDocumentRequest").
/// </summary>
public sealed record SupplierDocumentInput
{
    /// <summary>
    /// Gets the type of the document.
    /// </summary>
    public Optional<string?> DocumentType { get; init; }

    /// <summary>
    /// Gets the reference.
    /// </summary>
    public Optional<string?> Reference { get; init; }

    /// <summary>
    /// Gets the issue day ("yyyy-MM-dd").
    /// </summary>
    public Optional<string?> IssuedAt { get; init; }

    /// <summary>
    /// Gets the expiry day ("yyyy-MM-dd").
    /// </summary>
    public Optional<string?> ExpiresAt { get; init; }

    /// <summary>
    /// Gets a value indicating whether the document is mandatory.
    /// </summary>
    public Optional<bool?> IsMandatory { get; init; }

    /// <summary>
    /// Gets the stored file of the document.
    /// </summary>
    public Optional<Guid?> AttachmentId { get; init; }

    /// <summary>
    /// Gets the notes.
    /// </summary>
    public Optional<string?> Notes { get; init; }
}

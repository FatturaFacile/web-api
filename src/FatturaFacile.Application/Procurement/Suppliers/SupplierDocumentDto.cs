// <copyright file="SupplierDocumentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// A qualification document of a supplier (Laravel "SupplierDocumentResource").
/// </summary>
/// <param name="Id">The document.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="DocumentType">The type of the document.</param>
/// <param name="Reference">The reference.</param>
/// <param name="IssuedAt">The issue day.</param>
/// <param name="ExpiresAt">The expiry day.</param>
/// <param name="IsMandatory">Whether the document is mandatory.</param>
/// <param name="IsExpired">Whether the document is expired today.</param>
/// <param name="AttachmentId">The stored file.</param>
/// <param name="Notes">The notes.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A flat response contract that mirrors the Laravel resource field by field.")]
public sealed record SupplierDocumentDto(
    Guid Id,
    Guid SupplierId,
    string DocumentType,
    string? Reference,
    DateOnly? IssuedAt,
    DateOnly? ExpiresAt,
    bool IsMandatory,
    bool IsExpired,
    Guid? AttachmentId,
    string? Notes);

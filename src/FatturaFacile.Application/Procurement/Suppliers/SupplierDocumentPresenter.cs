// <copyright file="SupplierDocumentPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// Maps a supplier document to the response contract.
/// </summary>
public static class SupplierDocumentPresenter
{
    /// <summary>
    /// Maps a document.
    /// </summary>
    /// <param name="document">The document.</param>
    /// <param name="today">Today in the calendar of the tenant, to tell whether the document is expired.</param>
    /// <returns>The response record.</returns>
    public static SupplierDocumentDto Map(SupplierDocument document, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(document);
        return new SupplierDocumentDto(
            document.Id,
            document.SupplierId,
            document.DocumentType,
            document.Reference,
            document.IssuedAt,
            document.ExpiresAt,
            document.IsMandatory,
            document.IsExpired(today),
            document.AttachmentId,
            document.Notes);
    }
}

// <copyright file="RmaDocumentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.RmaEngine;

namespace FatturaFacile.Application.RmaEngine.Authorizations;

/// <summary>
/// A document or movement an RMA generated.
/// </summary>
/// <param name="Id">The link.</param>
/// <param name="RmaLineId">The line of the return the document belongs to.</param>
/// <param name="DocumentType">The type of the document.</param>
/// <param name="DocumentId">The identifier of the document.</param>
/// <param name="Reference">The reference of the document.</param>
/// <param name="Amount">The amount of the document.</param>
/// <param name="Meta">The details of the document.</param>
public sealed record RmaDocumentDto(Guid Id, Guid? RmaLineId, string DocumentType, Guid? DocumentId, string? Reference, decimal? Amount, JsonElement? Meta)
{
    /// <summary>
    /// Builds the view of a linked document.
    /// </summary>
    /// <param name="document">The linked document.</param>
    /// <returns>The view.</returns>
    public static RmaDocumentDto From(RmaLinkedDocument document)
    {
        ArgumentNullException.ThrowIfNull(document);
        return new RmaDocumentDto(
            document.Id,
            document.RmaLineId,
            document.DocumentType,
            document.DocumentId,
            document.Reference,
            document.Amount,
            document.Meta is null ? null : JsonSerializer.Deserialize<JsonElement>(document.Meta));
    }
}

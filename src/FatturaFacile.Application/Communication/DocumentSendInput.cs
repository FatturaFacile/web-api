// <copyright file="DocumentSendInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Communication;

/// <summary>An invoice or quote to send.</summary>
public sealed class DocumentSendInput
{
    /// <summary>Gets the document type: invoice, quote or delivery_note.</summary>
    public string? DocumentType { get; init; }

    /// <summary>Gets the document.</summary>
    public Guid? DocumentId { get; init; }

    /// <summary>Gets the channel.</summary>
    public string? Channel { get; init; }

    /// <summary>Gets the recipient; the contact of the document when omitted.</summary>
    public string? Recipient { get; init; }

    /// <summary>Gets a note added to the message.</summary>
    public string? Message { get; init; }

    /// <summary>Gets the language of the template.</summary>
    public string? Locale { get; init; }
}

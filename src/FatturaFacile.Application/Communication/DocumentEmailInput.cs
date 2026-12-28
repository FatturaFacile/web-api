// <copyright file="DocumentEmailInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Communication;

/// <summary>The body of the request that sends a sales document by e-mail.</summary>
public sealed class DocumentEmailInput
{
    /// <summary>Gets the recipient; the contact of the document when omitted.</summary>
    public string? To { get; init; }

    /// <summary>Gets a note added to the message.</summary>
    public string? Message { get; init; }
}

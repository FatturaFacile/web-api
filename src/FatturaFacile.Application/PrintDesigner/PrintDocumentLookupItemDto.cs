// <copyright file="PrintDocumentLookupItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>A document of the company a designer can pick for a preview.</summary>
/// <param name="Id">The document.</param>
/// <param name="Number">The number.</param>
/// <param name="Label">The number and the recipient.</param>
/// <param name="Language">The language of the recipient: it, de, fr or en.</param>
public sealed record PrintDocumentLookupItemDto(Guid Id, string Number, string Label, string Language);

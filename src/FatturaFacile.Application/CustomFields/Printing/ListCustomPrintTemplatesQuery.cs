// <copyright file="ListCustomPrintTemplatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>Lists the templates of the company and the system ones.</summary>
/// <param name="DocumentType">The document type filter.</param>
/// <param name="Language">The language filter.</param>
/// <param name="Brand">The brand filter.</param>
/// <param name="ProductLine">The product line filter.</param>
public sealed record ListCustomPrintTemplatesQuery(string? DocumentType, string? Language, string? Brand, string? ProductLine) : IRequest<IReadOnlyList<PrintTemplateDto>>;

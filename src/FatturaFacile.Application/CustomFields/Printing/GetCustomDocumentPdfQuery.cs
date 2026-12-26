// <copyright file="GetCustomDocumentPdfQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>Renders the PDF of a document with its template.</summary>
/// <param name="DocumentType">The document type.</param>
/// <param name="DocumentId">The document.</param>
/// <param name="TemplateId">The template to use instead.</param>
/// <param name="Locale">The language.</param>
public sealed record GetCustomDocumentPdfQuery(string DocumentType, Guid DocumentId, Guid? TemplateId, string? Locale) : IRequest<PrintedDocument>;

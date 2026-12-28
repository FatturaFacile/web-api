// <copyright file="PreviewCustomPrintTemplateQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>Renders a saved or unsaved template with a real or a sample document.</summary>
/// <param name="DocumentType">The document type.</param>
/// <param name="Template">The unsaved template.</param>
/// <param name="TemplateId">The saved template.</param>
/// <param name="DocumentId">The document; sample data without one.</param>
/// <param name="Locale">The language.</param>
/// <param name="Format">pdf (default) or html.</param>
public sealed record PreviewCustomPrintTemplateQuery(string? DocumentType, PrintTemplateInput? Template, Guid? TemplateId, Guid? DocumentId, string? Locale, string? Format) : IRequest<PrintedDocument>;

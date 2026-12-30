// <copyright file="AssignCustomDocumentTemplateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>Chooses or clears the template of a document.</summary>
/// <param name="DocumentType">The document type.</param>
/// <param name="DocumentId">The document.</param>
/// <param name="PrintTemplateId">The template.</param>
public sealed record AssignCustomDocumentTemplateCommand(string DocumentType, Guid DocumentId, Guid? PrintTemplateId) : IRequest<PrintTemplateAssignment>;

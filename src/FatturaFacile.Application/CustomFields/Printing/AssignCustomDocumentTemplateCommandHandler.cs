// <copyright file="AssignCustomDocumentTemplateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.CustomFields;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>Handles <see cref="AssignCustomDocumentTemplateCommand"/>.</summary>
/// <param name="templates">The templates.</param>
/// <param name="documents">The documents.</param>
/// <param name="assignments">The assignments.</param>
/// <param name="quotes">The quotes.</param>
/// <param name="tenantProvider">The tenantProvider.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
public sealed class AssignCustomDocumentTemplateCommandHandler(
    CustomPrintTemplates templates,
    PrintDocumentReader documents,
    IRepository<DocumentPrintTemplate> assignments,
    IRepository<Quote> quotes,
    ITenantProvider tenantProvider,
    IUnitOfWork unitOfWork) : IRequestHandler<AssignCustomDocumentTemplateCommand, PrintTemplateAssignment>
{
    /// <inheritdoc/>
    public Task<PrintTemplateAssignment> Handle(AssignCustomDocumentTemplateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PrintTemplateAssignment> HandleCoreAsync(AssignCustomDocumentTemplateCommand request, CancellationToken cancellationToken)
    {
        var (type, documentId) = (request.DocumentType, request.DocumentId);
        _ = await documents.ReadAsync(type, documentId, cancellationToken).ConfigureAwait(false);
        if (request.PrintTemplateId is { } templateId)
        {
            var template = await templates.GetAsync(templateId, cancellationToken).ConfigureAwait(false);
            if (!template.IsActive || !string.Equals(template.DocumentType, type, StringComparison.Ordinal))
            {
                throw CustomPrintTemplateErrors.TemplateNotFound();
            }
        }

        var row = (await assignments.ListAsync(a => a.DocumentType == type && a.DocumentId == documentId, cancellationToken).ConfigureAwait(false))
            .FirstOrDefault();
        if (row is null)
        {
            row = new DocumentPrintTemplate { DocumentType = type, DocumentId = documentId, PrintTemplateId = request.PrintTemplateId };
            row.AssignTenant(tenantProvider.TenantId);
            await assignments.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            row.PrintTemplateId = request.PrintTemplateId;
            assignments.Update(row);
        }

        if (string.Equals(type, "quote", StringComparison.Ordinal)
            && (await quotes.ListAsync(q => q.Id == documentId, cancellationToken).ConfigureAwait(false)).FirstOrDefault() is { } quote)
        {
            quote.AssignPrintTemplate(request.PrintTemplateId);
            quotes.Update(quote);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new PrintTemplateAssignment(request.PrintTemplateId);
    }
}

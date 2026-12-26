// <copyright file="GetCustomDocumentPdfQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CustomFields;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>Handles <see cref="GetCustomDocumentPdfQuery"/>.</summary>
/// <param name="templates">The templates.</param>
/// <param name="repository">The repository.</param>
/// <param name="assignments">The assignments.</param>
/// <param name="builder">The builder.</param>
/// <param name="renderer">The renderer.</param>
public sealed class GetCustomDocumentPdfQueryHandler(
    CustomPrintTemplates templates,
    IRepository<CustomPrintTemplate> repository,
    IRepository<DocumentPrintTemplate> assignments,
    PrintDocumentDataBuilder builder,
    CustomPrintRenderer renderer) : IRequestHandler<GetCustomDocumentPdfQuery, PrintedDocument>
{
    /// <inheritdoc/>
    public Task<PrintedDocument> Handle(GetCustomDocumentPdfQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PrintedDocument> HandleCoreAsync(GetCustomDocumentPdfQuery request, CancellationToken cancellationToken)
    {
        var data = await builder.ForDocumentAsync(request.DocumentType, request.DocumentId, request.Locale, cancellationToken).ConfigureAwait(false);
        var template = request.TemplateId is { } wanted
            ? await RequestedAsync(wanted, request.DocumentType, cancellationToken).ConfigureAwait(false)
            : await ChosenAsync(request, data.Language, cancellationToken).ConfigureAwait(false);
        var number = CustomFieldScalars.Text(PrintTemplateEngine.Lookup("document.number", data.Variables));
        var safe = new string([.. number.Select(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_' or '.' ? c : '-')]);
        return new PrintedDocument(renderer.Pdf(PrintTemplateLayout.Of(template), data), PrintedDocument.Pdf, request.DocumentType + "-" + safe + ".pdf");
    }

    private async Task<CustomPrintTemplate> RequestedAsync(Guid id, string documentType, CancellationToken cancellationToken)
    {
        var template = await templates.GetAsync(id, cancellationToken).ConfigureAwait(false);
        return template.IsActive && string.Equals(template.DocumentType, documentType, StringComparison.Ordinal)
            ? template
            : throw CustomPrintTemplateErrors.TemplateNotFound();
    }

    private async Task<CustomPrintTemplate> ChosenAsync(GetCustomDocumentPdfQuery request, string language, CancellationToken cancellationToken)
    {
        var (type, documentId) = (request.DocumentType, request.DocumentId);
        var active = await repository.ListAsync(t => t.DocumentType == type && t.IsActive, cancellationToken).ConfigureAwait(false);
        var assigned = (await assignments.ListAsync(a => a.DocumentType == type && a.DocumentId == documentId, cancellationToken).ConfigureAwait(false))
            .FirstOrDefault()?.PrintTemplateId;
        return active.FirstOrDefault(t => t.Id == assigned)
            ?? PrintTemplateResolver.Resolve(active, language, brand: null, productLine: null)
            ?? throw CustomPrintTemplateErrors.TemplateNotFound();
    }
}

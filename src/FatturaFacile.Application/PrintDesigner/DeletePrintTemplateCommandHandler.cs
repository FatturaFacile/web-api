// <copyright file="DeletePrintTemplateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PrintDesigner;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Handles <see cref="DeletePrintTemplateCommand"/>.</summary>
/// <param name="loader">The template loader.</param>
/// <param name="templates">The templates.</param>
public sealed class DeletePrintTemplateCommandHandler(PrintTemplateLoader loader, IRepository<PrintDocumentTemplate> templates)
    : IRequestHandler<DeletePrintTemplateCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeletePrintTemplateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeletePrintTemplateCommand request, CancellationToken cancellationToken)
    {
        var template = await loader.FindEditableAsync(request.Id, cancellationToken).ConfigureAwait(false);
        templates.Remove(template);
        return Unit.Value;
    }
}

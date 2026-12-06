// <copyright file="DeleteDocumentTemplateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Settings;
using MediatR;

namespace FatturaFacile.Application.Settings.DocumentTemplates;

/// <summary>
/// Handles <see cref="DeleteDocumentTemplateCommand"/> (soft delete through the audit interceptor).
/// </summary>
/// <param name="templates">The template repository.</param>
/// <param name="executor">The query executor.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteDocumentTemplateCommandHandler(IRepository<DocumentTemplate> templates, IQueryExecutor executor, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteDocumentTemplateCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteDocumentTemplateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.DocumentType, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(string type, CancellationToken cancellationToken)
    {
        var existing = await executor.ToListAsync(templates.Query().Where(t => t.DocumentType == type), cancellationToken).ConfigureAwait(false);
        foreach (var template in existing)
        {
            templates.Remove(template);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}

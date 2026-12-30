// <copyright file="DeleteReplyTemplateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CertifiedMail;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>Handles <see cref="DeleteReplyTemplateCommand"/>.</summary>
/// <param name="templates">The templates.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteReplyTemplateCommandHandler(IRepository<CertifiedReplyTemplate> templates, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteReplyTemplateCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteReplyTemplateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteReplyTemplateCommand request, CancellationToken cancellationToken)
    {
        var template = await templates.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw CertifiedMailErrors.TemplateNotFound();
        if (template.IsSystem || template.TenantId is null)
        {
            throw CertifiedMailErrors.TemplateSystemReadonly();
        }

        templates.Remove(template);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}

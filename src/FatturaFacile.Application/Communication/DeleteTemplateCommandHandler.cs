// <copyright file="DeleteTemplateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Handles <see cref="DeleteTemplateCommand"/>.</summary>
/// <param name="templates">The templates.</param>
/// <param name="rules">The template rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteTemplateCommandHandler(IRepository<CommunicationTemplate> templates, CommunicationTemplates rules, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteTemplateCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteTemplateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteTemplateCommand request, CancellationToken cancellationToken)
    {
        templates.Remove(await rules.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false));
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}

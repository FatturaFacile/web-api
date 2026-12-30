// <copyright file="DeleteOmniTemplateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.OmnichannelMessaging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Handles <see cref="DeleteOmniTemplateCommand"/>.</summary>
/// <param name="templates">The templates.</param>
/// <param name="rules">The template rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteOmniTemplateCommandHandler(IRepository<OmniMessageTemplate> templates, OmniTemplates rules, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteOmniTemplateCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteOmniTemplateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteOmniTemplateCommand request, CancellationToken cancellationToken)
    {
        var template = await rules.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        templates.Remove(template);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}

// <copyright file="UpdateTemplateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Handles <see cref="UpdateTemplateCommand"/>.</summary>
/// <param name="templates">The templates.</param>
/// <param name="rules">The template rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateTemplateCommandHandler(IRepository<CommunicationTemplate> templates, CommunicationTemplates rules, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateTemplateCommand, CommunicationTemplateDto>
{
    /// <inheritdoc/>
    public Task<CommunicationTemplateDto> Handle(UpdateTemplateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CommunicationTemplateDto> HandleCoreAsync(UpdateTemplateCommand request, CancellationToken cancellationToken)
    {
        var template = await rules.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await rules.ApplyAsync(template, request.Input, cancellationToken).ConfigureAwait(false);
        templates.Update(template);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return rules.Present(template);
    }
}

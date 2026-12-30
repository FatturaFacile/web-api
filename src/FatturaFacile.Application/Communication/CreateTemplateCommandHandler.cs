// <copyright file="CreateTemplateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Handles <see cref="CreateTemplateCommand"/>.</summary>
/// <param name="templates">The templates.</param>
/// <param name="rules">The template rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateTemplateCommandHandler(IRepository<CommunicationTemplate> templates, CommunicationTemplates rules, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateTemplateCommand, CommunicationTemplateDto>
{
    /// <inheritdoc/>
    public Task<CommunicationTemplateDto> Handle(CreateTemplateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CommunicationTemplateDto> HandleCoreAsync(CreateTemplateCommand request, CancellationToken cancellationToken)
    {
        CommunicationTemplate template = new();
        await rules.ApplyAsync(template, request.Input, cancellationToken).ConfigureAwait(false);
        await templates.AddAsync(template, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return rules.Present(template);
    }
}

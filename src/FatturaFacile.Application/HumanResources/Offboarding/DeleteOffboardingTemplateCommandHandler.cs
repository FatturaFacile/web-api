// <copyright file="DeleteOffboardingTemplateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Offboarding;

/// <summary>Handles <see cref="DeleteOffboardingTemplateCommand"/>.</summary>
/// <param name="templates">The templates.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteOffboardingTemplateCommandHandler(IRepository<OnboardingTemplate> templates, IUnitOfWork unitOfWork) : IRequestHandler<DeleteOffboardingTemplateCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteOffboardingTemplateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteOffboardingTemplateCommand request, CancellationToken cancellationToken)
    {
        var id = request.Id;
        var template = (await templates.ListAsync(x => x.Id == id && x.Kind == OnboardingKinds.Offboarding, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw OffboardingErrors.TemplateNotFound();
        templates.Remove(template);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}

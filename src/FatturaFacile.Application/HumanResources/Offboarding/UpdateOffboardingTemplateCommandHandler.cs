// <copyright file="UpdateOffboardingTemplateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Onboarding;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Offboarding;

/// <summary>Handles <see cref="UpdateOffboardingTemplateCommand"/>.</summary>
/// <param name="templates">The templates.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateOffboardingTemplateCommandHandler(IRepository<OnboardingTemplate> templates, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateOffboardingTemplateCommand, OnboardingTemplateDto>
{
    /// <inheritdoc/>
    public Task<OnboardingTemplateDto> Handle(UpdateOffboardingTemplateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OnboardingTemplateDto> HandleCoreAsync(UpdateOffboardingTemplateCommand request, CancellationToken cancellationToken)
    {
        var id = request.Id;
        var template = (await templates.ListAsync(x => x.Id == id && x.Kind == OnboardingKinds.Offboarding, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw OffboardingErrors.TemplateNotFound();
        if (request.Name.Or(fallback: null)?.Trim() is { } name)
        {
            if (await templates.AnyAsync(x => x.Name == name && x.Id != id, cancellationToken).ConfigureAwait(false))
            {
                throw OnboardingErrors.TemplateNameExists();
            }

            template.Name = name;
        }

        if (request.Tasks.Or(fallback: null) is { } tasks)
        {
            template.Tasks = OnboardingTemplateTasks.Write(OffboardingValidation.TasksOf(tasks));
        }

        templates.Update(template);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return OffboardingTemplateViews.TemplateOf(template);
    }
}

// <copyright file="CreateOffboardingTemplateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Onboarding;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Offboarding;

/// <summary>Handles <see cref="CreateOffboardingTemplateCommand"/>.</summary>
/// <param name="templates">The templates.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateOffboardingTemplateCommandHandler(IRepository<OnboardingTemplate> templates, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateOffboardingTemplateCommand, OnboardingTemplateDto>
{
    /// <inheritdoc/>
    public Task<OnboardingTemplateDto> Handle(CreateOffboardingTemplateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OnboardingTemplateDto> HandleCoreAsync(CreateOffboardingTemplateCommand request, CancellationToken cancellationToken)
    {
        var name = request.Name.Value!.Trim();
        if (await templates.AnyAsync(x => x.Name == name, cancellationToken).ConfigureAwait(false))
        {
            throw OnboardingErrors.TemplateNameExists();
        }

        var template = new OnboardingTemplate
        {
            Kind = OnboardingKinds.Offboarding,
            Name = name,
            Tasks = OnboardingTemplateTasks.Write(OffboardingValidation.TasksOf(request.Tasks.Value!)),
        };
        await templates.AddAsync(template, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return OffboardingTemplateViews.TemplateOf(template);
    }
}

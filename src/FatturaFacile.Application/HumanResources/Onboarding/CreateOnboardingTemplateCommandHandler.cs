// <copyright file="CreateOnboardingTemplateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Onboarding;

/// <summary>Handles <see cref="CreateOnboardingTemplateCommand"/>.</summary>
/// <param name="templates">The templates.</param>
public sealed class CreateOnboardingTemplateCommandHandler(IRepository<OnboardingTemplate> templates) : IRequestHandler<CreateOnboardingTemplateCommand, OnboardingTemplateDto>
{
    /// <inheritdoc/>
    public Task<OnboardingTemplateDto> Handle(CreateOnboardingTemplateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OnboardingTemplateDto> HandleCoreAsync(CreateOnboardingTemplateCommand request, CancellationToken cancellationToken)
    {
        var name = request.Name.Value!.Trim();
        if (await templates.AnyAsync(x => x.Name == name, cancellationToken).ConfigureAwait(false))
        {
            throw OnboardingErrors.TemplateNameExists();
        }

        var tasks = request.Tasks.Value!.Select(x => new OnboardingTemplateTaskDto(x.Title.Value!.Trim(), x.DueAfterDays.Or(fallback: null))).ToList();
        var template = new OnboardingTemplate { Kind = OnboardingKinds.Onboarding, Name = name, Tasks = OnboardingTemplateTasks.Write(tasks) };
        await templates.AddAsync(template, cancellationToken).ConfigureAwait(false);
        return new OnboardingTemplateDto { Id = template.Id, Kind = template.Kind, Name = name, Tasks = tasks, CreatedAt = template.CreatedAt };
    }
}

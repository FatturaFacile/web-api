// <copyright file="InstallDefaultSurveyTemplatesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.CustomerSatisfaction;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// Creates the missing stock rules; a rule the company already has, even changed, is left alone.
/// </summary>
/// <param name="templates">The rules.</param>
/// <param name="translator">The translator.</param>
/// <param name="tenantProvider">The active company.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class InstallDefaultSurveyTemplatesCommandHandler(
    IRepository<SurveyTemplate> templates,
    ITranslator translator,
    ITenantProvider tenantProvider,
    IUnitOfWork unitOfWork)
    : IRequestHandler<InstallDefaultSurveyTemplatesCommand, SurveyDefaultsResultDto>
{
    /// <inheritdoc/>
    public Task<SurveyDefaultsResultDto> Handle(InstallDefaultSurveyTemplatesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<SurveyDefaultsResultDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var existing = (await templates.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false))
            .Select(t => t.Code)
            .ToHashSet(StringComparer.Ordinal);
        var missing = SurveyTemplateDefaults.All.Where(d => !existing.Contains(d.Code)).ToList();
        foreach (var definition in missing)
        {
            var template = await SurveyTemplateDefaults.BuildAsync(definition, translator, cancellationToken).ConfigureAwait(false);
            template.AssignTenant(tenantProvider.TenantId);
            await templates.AddAsync(template, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new SurveyDefaultsResultDto(missing.Count);
    }
}

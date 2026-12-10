// <copyright file="UpdateClmClauseTemplateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Domain.Clm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Clm.ClauseTemplates;

/// <summary>
/// Handles <see cref="UpdateClmClauseTemplateCommand"/>: a global template cannot be changed, and translations that are sent
/// empty keep the stored ones (Laravel "??").
/// </summary>
/// <param name="catalogue">The CLM catalogue.</param>
/// <param name="templates">The clause templates.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateClmClauseTemplateCommandHandler(ClmCatalogue catalogue, IRepository<ClmClauseTemplate> templates, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateClmClauseTemplateCommand, ClmClauseTemplateDto>
{
    /// <inheritdoc/>
    public Task<ClmClauseTemplateDto> Handle(UpdateClmClauseTemplateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ClmClauseTemplateDto> HandleCoreAsync(UpdateClmClauseTemplateCommand command, CancellationToken cancellationToken)
    {
        var template = await catalogue.RequireTemplateAsync(command.Id, cancellationToken).ConfigureAwait(false);
        if (template.TenantId is null)
        {
            throw ClmErrors.GlobalTemplateReadonly();
        }

        template.Revise(new ClmClauseTemplateValues(
            command.Code.Value ?? template.Code,
            command.Category.Value ?? template.Category,
            command.Title.Value ?? template.Title,
            ClmJson.SerializeMap(command.TitleTranslations.Value) ?? template.TitleTranslations,
            command.Body.Value ?? template.Body,
            ClmJson.SerializeMap(command.BodyTranslations.Value) ?? template.BodyTranslations,
            command.IsOnerousArt1341.Value ?? template.IsOnerousArt1341,
            command.GoverningLaw.Value ?? template.GoverningLaw,
            command.IsActive.Value ?? template.IsActive,
            command.SortOrder.Value ?? template.SortOrder));
        templates.Update(template);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ClmPresenter.PresentTemplate(template, ClmJson.CurrentLocale);
    }
}

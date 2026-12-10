// <copyright file="CreateClmClauseTemplateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Domain.Clm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Clm.ClauseTemplates;

/// <summary>
/// Handles <see cref="CreateClmClauseTemplateCommand"/>.
/// </summary>
/// <param name="templates">The clause templates.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateClmClauseTemplateCommandHandler(IRepository<ClmClauseTemplate> templates, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateClmClauseTemplateCommand, ClmClauseTemplateDto>
{
    /// <inheritdoc/>
    public Task<ClmClauseTemplateDto> Handle(CreateClmClauseTemplateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ClmClauseTemplateDto> HandleCoreAsync(CreateClmClauseTemplateCommand command, CancellationToken cancellationToken)
    {
        var template = new ClmClauseTemplate(new ClmClauseTemplateValues(
            command.Code.Value!,
            command.Category.Value!,
            command.Title.Value!,
            ClmJson.SerializeMap(command.TitleTranslations.Value),
            command.Body.Value!,
            ClmJson.SerializeMap(command.BodyTranslations.Value),
            command.IsOnerousArt1341.Value ?? false,
            command.GoverningLaw.Value ?? ClmGoverningLaws.SwissCo,
            command.IsActive.Value ?? true,
            command.SortOrder.Value ?? 0));
        await templates.AddAsync(template, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ClmPresenter.PresentTemplate(template, ClmJson.CurrentLocale);
    }
}

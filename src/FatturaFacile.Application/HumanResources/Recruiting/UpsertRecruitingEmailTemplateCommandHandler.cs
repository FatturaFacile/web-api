// <copyright file="UpsertRecruitingEmailTemplateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Handles <see cref="UpsertRecruitingEmailTemplateCommand"/>.</summary>
/// <param name="templates">The templates.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpsertRecruitingEmailTemplateCommandHandler(IRepository<RecruitingEmailTemplate> templates, IUnitOfWork unitOfWork)
    : IRequestHandler<UpsertRecruitingEmailTemplateCommand, RecruitingEmailTemplateDto>
{
    /// <inheritdoc/>
    public Task<RecruitingEmailTemplateDto> Handle(UpsertRecruitingEmailTemplateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RecruitingEmailTemplateDto> HandleCoreAsync(UpsertRecruitingEmailTemplateCommand request, CancellationToken cancellationToken)
    {
        if (!ApplicationStages.All.Contains(request.Stage, StringComparer.Ordinal) || !RecruitingLocales.All.Contains(request.Locale, StringComparer.Ordinal))
        {
            throw RecruitingErrors.EmailTemplateNotFound();
        }

        var stage = request.Stage;
        var locale = request.Locale;
        var template = (await templates.ListAsync(x => x.Stage == stage && x.Locale == locale, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var isNew = template is null;
        template ??= new RecruitingEmailTemplate { Stage = stage, Locale = locale };
        template.Subject = request.Subject.Value!;
        template.Body = request.Body.Value!;
        template.IsEnabled = request.IsEnabled.Value!.Value;
        if (isNew)
        {
            await templates.AddAsync(template, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            templates.Update(template);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return RecruitingEmailTemplateViews.StoredOf(template);
    }
}

// <copyright file="SaveReplyTemplateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CertifiedMail;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>Handles <see cref="SaveReplyTemplateCommand"/>.</summary>
/// <param name="templates">The templates.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveReplyTemplateCommandHandler(IRepository<CertifiedReplyTemplate> templates, IUnitOfWork unitOfWork)
    : IRequestHandler<SaveReplyTemplateCommand, ReplyTemplateDto>
{
    /// <inheritdoc/>
    public Task<ReplyTemplateDto> Handle(SaveReplyTemplateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ReplyTemplateDto> HandleCoreAsync(SaveReplyTemplateCommand request, CancellationToken cancellationToken)
    {
        var template = request.Id is { } id
            ? await templates.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw CertifiedMailErrors.TemplateNotFound()
            : new CertifiedReplyTemplate();
        if (request.Id is not null && (template.IsSystem || template.TenantId is null))
        {
            throw CertifiedMailErrors.TemplateSystemReadonly();
        }

        template.Code = request.Code.Value ?? template.Code;
        template.Jurisdiction = request.Jurisdiction.Value ?? template.Jurisdiction;
        template.Locale = request.Locale.Value ?? template.Locale;
        template.Name = request.Name.Value ?? template.Name;
        template.SubjectTemplate = request.SubjectTemplate.Value ?? template.SubjectTemplate;
        template.BodyTemplate = request.BodyTemplate.Value ?? template.BodyTemplate;
        template.IsActive = request.IsActive.Value ?? template.IsActive;
        if (request.ApplicableCategories.HasValue)
        {
            template.ApplicableCategories = CertifiedMailJson.Write(request.ApplicableCategories.Value ?? []);
        }

        var (code, locale, own) = (template.Code, template.Locale, template.Id);
        if (await templates.AnyAsync(t => t.TenantId != null && t.Code == code && t.Locale == locale && t.Id != own, cancellationToken).ConfigureAwait(false))
        {
            throw CertifiedMailErrors.CodeTaken();
        }

        if (request.Id is null)
        {
            await templates.AddAsync(template, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ReplyTemplateViews.ToView(template);
    }
}

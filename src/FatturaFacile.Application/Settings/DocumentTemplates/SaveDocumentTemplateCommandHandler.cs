// <copyright file="SaveDocumentTemplateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Settings;
using MediatR;

namespace FatturaFacile.Application.Settings.DocumentTemplates;

/// <summary>
/// Handles <see cref="SaveDocumentTemplateCommand"/> ("firstOrNew" by document type, then the supplied fields).
/// </summary>
/// <param name="templates">The template repository.</param>
/// <param name="executor">The query executor.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SaveDocumentTemplateCommandHandler(
    IRepository<DocumentTemplate> templates,
    IQueryExecutor executor,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<SaveDocumentTemplateCommand, DocumentTemplateDto>
{
    /// <inheritdoc/>
    public Task<DocumentTemplateDto> Handle(SaveDocumentTemplateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DocumentTemplateDto> HandleCoreAsync(SaveDocumentTemplateCommand command, CancellationToken cancellationToken)
    {
        var type = command.DocumentType;
        var existing = await executor.ToListAsync(templates.Query().Where(t => t.DocumentType == type), cancellationToken).ConfigureAwait(false);
        var template = existing.Count > 0 ? existing[0] : null;
        var isNew = template is null;
        template ??= new DocumentTemplate(type);

        if (command.PrimaryColor.HasValue)
        {
            template.ChangePrimaryColor(command.PrimaryColor.Value);
        }

        if (command.SecondaryColor.HasValue)
        {
            template.ChangeSecondaryColor(command.SecondaryColor.Value);
        }

        if (command.FooterText.HasValue)
        {
            template.ChangeFooterText(command.FooterText.Value);
        }

        if (command.LogoBase64.HasValue)
        {
            template.ChangeLogo(command.LogoBase64.Value);
        }

        if (isNew)
        {
            await templates.AddAsync(template, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            templates.Update(template);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<DocumentTemplateDto>(template);
    }
}

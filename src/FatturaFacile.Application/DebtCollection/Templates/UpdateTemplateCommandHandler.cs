// <copyright file="UpdateTemplateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.DebtCollection.Common;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DebtCollection.Templates;

/// <summary>Handles <see cref="UpdateTemplateCommand"/>.</summary>
/// <param name="templates">The templates.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateTemplateCommandHandler(IRepository<DunningTemplate> templates, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<UpdateTemplateCommand, TemplateDto>
{
    /// <inheritdoc/>
    public Task<TemplateDto> Handle(UpdateTemplateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TemplateDto> HandleCoreAsync(UpdateTemplateCommand request, CancellationToken cancellationToken)
    {
        var template = await templates.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw DebtNoticeErrors.TemplateNotFound();
        var subject = request.Subject.Value ?? template.Subject;
        var body = request.Body.Value!;
        if (template.TenantId is null)
        {
            template = new DunningTemplate { Code = template.Code, Locale = template.Locale, Jurisdiction = template.Jurisdiction, Subject = subject, Body = body };
            await templates.AddAsync(template, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            template.Subject = subject;
            template.Body = body;
            templates.Update(template);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<TemplateDto>(template);
    }
}

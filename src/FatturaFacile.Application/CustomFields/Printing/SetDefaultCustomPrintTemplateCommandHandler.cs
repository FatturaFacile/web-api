// <copyright file="SetDefaultCustomPrintTemplateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.CustomFields;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>Handles <see cref="SetDefaultCustomPrintTemplateCommand"/>.</summary>
/// <param name="templates">The templates.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="repository">The repository.</param>
public sealed class SetDefaultCustomPrintTemplateCommandHandler(
    CustomPrintTemplates templates,
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IRepository<CustomPrintTemplate> repository) : IRequestHandler<SetDefaultCustomPrintTemplateCommand, PrintTemplateDto>
{
    /// <inheritdoc/>
    public Task<PrintTemplateDto> Handle(SetDefaultCustomPrintTemplateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PrintTemplateDto> HandleCoreAsync(SetDefaultCustomPrintTemplateCommand request, CancellationToken cancellationToken)
    {
        var template = await templates.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        // A new copy is saved as added; only a stored template read without tracking needs an update.
        var copied = template.IsSystem || template.TenantId is null;
        if (copied)
        {
            template = await templates.CopyAsync(template, cancellationToken).ConfigureAwait(false);
        }

        template.IsDefault = true;
        template.IsActive = true;
        if (!copied)
        {
            repository.Update(template);
        }

        await templates.ClaimDefaultAsync(template, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return PrintTemplateDtos.Of(mapper, template, full: true);
    }
}

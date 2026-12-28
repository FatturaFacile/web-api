// <copyright file="UpdateCustomPrintTemplateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.CustomFields;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>Handles <see cref="UpdateCustomPrintTemplateCommand"/>.</summary>
/// <param name="templates">The templates.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="repository">The repository.</param>
public sealed class UpdateCustomPrintTemplateCommandHandler(
    CustomPrintTemplates templates,
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IRepository<CustomPrintTemplate> repository) : IRequestHandler<UpdateCustomPrintTemplateCommand, PrintTemplateDto>
{
    /// <inheritdoc/>
    public Task<PrintTemplateDto> Handle(UpdateCustomPrintTemplateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PrintTemplateDto> HandleCoreAsync(UpdateCustomPrintTemplateCommand request, CancellationToken cancellationToken)
    {
        var template = await templates.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await templates.EnsureWritableAsync(template, cancellationToken).ConfigureAwait(false);
        await templates.EnsureBlocksAsync(request.Input.Blocks.Value, template.DocumentType, cancellationToken).ConfigureAwait(false);
        CustomPrintTemplates.Apply(template, request.Input);
        template.Version++;
        repository.Update(template);
        await templates.ClaimDefaultAsync(template, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return PrintTemplateDtos.Of(mapper, template, full: true);
    }
}

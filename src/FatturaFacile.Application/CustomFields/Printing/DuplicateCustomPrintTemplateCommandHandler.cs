// <copyright file="DuplicateCustomPrintTemplateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>Handles <see cref="DuplicateCustomPrintTemplateCommand"/>.</summary>
/// <param name="templates">The templates.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
/// <param name="mapper">The mapper.</param>
public sealed class DuplicateCustomPrintTemplateCommandHandler(
    CustomPrintTemplates templates,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<DuplicateCustomPrintTemplateCommand, PrintTemplateDto>
{
    /// <inheritdoc/>
    public Task<PrintTemplateDto> Handle(DuplicateCustomPrintTemplateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PrintTemplateDto> HandleCoreAsync(DuplicateCustomPrintTemplateCommand request, CancellationToken cancellationToken)
    {
        var source = await templates.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var copy = await templates.CopyAsync(source, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return PrintTemplateDtos.Of(mapper, copy, full: true);
    }
}

// <copyright file="CreateCustomPrintTemplateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>Handles <see cref="CreateCustomPrintTemplateCommand"/>.</summary>
/// <param name="templates">The templates.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateCustomPrintTemplateCommandHandler(
    CustomPrintTemplates templates,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<CreateCustomPrintTemplateCommand, PrintTemplateDto>
{
    /// <inheritdoc/>
    public Task<PrintTemplateDto> Handle(CreateCustomPrintTemplateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PrintTemplateDto> HandleCoreAsync(CreateCustomPrintTemplateCommand request, CancellationToken cancellationToken)
    {
        var type = request.Input.DocumentType.Value!;
        await templates.EnsureBlocksAsync(request.Input.Blocks.Value, type, cancellationToken).ConfigureAwait(false);
        var template = await templates.AddAsync(request.Input, type, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return PrintTemplateDtos.Of(mapper, template, full: true);
    }
}

// <copyright file="GetCustomPrintTemplateQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using MediatR;

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>Handles <see cref="GetCustomPrintTemplateQuery"/>.</summary>
/// <param name="templates">The templates.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetCustomPrintTemplateQueryHandler(
    CustomPrintTemplates templates,
    IMapper mapper) : IRequestHandler<GetCustomPrintTemplateQuery, PrintTemplateDto>
{
    /// <inheritdoc/>
    public Task<PrintTemplateDto> Handle(GetCustomPrintTemplateQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PrintTemplateDto> HandleCoreAsync(GetCustomPrintTemplateQuery request, CancellationToken cancellationToken)
    {
        var template = await templates.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return PrintTemplateDtos.Of(mapper, template, full: true);
    }
}

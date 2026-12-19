// <copyright file="ListSignatureTemplatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.ElectronicSignature;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Handles <see cref="ListSignatureTemplatesQuery"/>.</summary>
/// <param name="templates">The templates.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListSignatureTemplatesQueryHandler(IRepository<SignatureTemplate> templates, IMapper mapper)
    : IRequestHandler<ListSignatureTemplatesQuery, IReadOnlyList<SignatureTemplateDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<SignatureTemplateDto>> Handle(ListSignatureTemplatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<SignatureTemplateDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var rows = await templates.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var ordered = rows.OrderBy(t => t.DocumentType, StringComparer.Ordinal).ThenBy(t => t.Name, StringComparer.OrdinalIgnoreCase).ThenBy(t => t.Id);
        return [.. ordered.Select(mapper.Map<SignatureTemplateDto>)];
    }
}

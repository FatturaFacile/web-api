// <copyright file="ListDocumentTemplatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using AutoMapper.QueryableExtensions;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Settings;
using MediatR;

namespace FatturaFacile.Application.Settings.DocumentTemplates;

/// <summary>
/// Handles <see cref="ListDocumentTemplatesQuery"/>.
/// </summary>
/// <param name="templates">The template repository.</param>
/// <param name="executor">The query executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListDocumentTemplatesQueryHandler(IRepository<DocumentTemplate> templates, IQueryExecutor executor, IMapper mapper)
    : IRequestHandler<ListDocumentTemplatesQuery, IReadOnlyList<DocumentTemplateDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<DocumentTemplateDto>> Handle(ListDocumentTemplatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var query = templates.Query()
            .OrderBy(t => t.DocumentType)
            .ProjectTo<DocumentTemplateDto>(mapper.ConfigurationProvider);
        return executor.ToListAsync(query, cancellationToken);
    }
}

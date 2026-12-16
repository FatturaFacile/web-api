// <copyright file="ListTemplatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DebtCollection.Templates;

/// <summary>Handles <see cref="ListTemplatesQuery"/>.</summary>
/// <param name="templates">The templates.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListTemplatesQueryHandler(IRepository<DunningTemplate> templates, IMapper mapper) : IRequestHandler<ListTemplatesQuery, IReadOnlyList<TemplateDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<TemplateDto>> Handle(ListTemplatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool Matches(string value, string? wanted) => string.IsNullOrEmpty(wanted) || string.Equals(value, wanted, StringComparison.Ordinal);

    private async Task<IReadOnlyList<TemplateDto>> HandleCoreAsync(ListTemplatesQuery request, CancellationToken cancellationToken)
    {
        var code = request.Code.Value;
        var locale = request.Locale.Value;
        var rows = await templates
            .ListAsync(t => t.Code != DunningTemplateCodes.Labels && t.Code != DunningTemplateCodes.Betreibung, cancellationToken)
            .ConfigureAwait(false);
        var kept = rows.Where(t => Matches(t.Code, code) && Matches(t.Locale, locale));
        return
        [
            .. kept
                .OrderBy(t => t.Code, StringComparer.Ordinal)
                .ThenBy(t => t.Locale, StringComparer.Ordinal)
                .ThenBy(t => t.TenantId is null ? 1 : 0)
                .Select(mapper.Map<TemplateDto>),
        ];
    }
}

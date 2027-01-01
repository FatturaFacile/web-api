// <copyright file="ListCrmLeadSourcesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>Handles <see cref="ListCrmLeadSourcesQuery"/>.</summary>
/// <param name="sources">The sources.</param>
public sealed class ListCrmLeadSourcesQueryHandler(IRepository<CrmLeadSource> sources)
    : IRequestHandler<ListCrmLeadSourcesQuery, IReadOnlyList<CrmLeadSourceDetailDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CrmLeadSourceDetailDto>> Handle(ListCrmLeadSourcesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<CrmLeadSourceDetailDto>> HandleCoreAsync(ListCrmLeadSourcesQuery request, CancellationToken cancellationToken)
    {
        var id = request.Id;
        var found = await sources.ListAsync(s => id == null || s.Id == id, cancellationToken).ConfigureAwait(false);
        return id is { } key && found.Count == 0
            ? throw EntityNotFoundException.For(nameof(CrmLeadSource), key)
            : [.. found.OrderBy(s => s.Name, StringComparer.OrdinalIgnoreCase).Select(CrmLeadSourceDetailDto.From)];
    }
}

// <copyright file="ListAccountMappingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.GroupConsolidation;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Handles <see cref="ListAccountMappingsQuery"/>.</summary>
/// <param name="mappings">The mappings.</param>
/// <param name="views">The views.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListAccountMappingsQueryHandler(IRepository<PerimeterAccountMapping> mappings, PerimeterViews views, IMapper mapper)
    : IRequestHandler<ListAccountMappingsQuery, IReadOnlyList<AccountMappingDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<AccountMappingDto>> Handle(ListAccountMappingsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<AccountMappingDto>> HandleCoreAsync(ListAccountMappingsQuery request, CancellationToken cancellationToken)
    {
        var perimeter = await views.RequireAsync(request.PerimeterId, cancellationToken).ConfigureAwait(false);
        var rows = await mappings.ListAsync(m => m.PerimeterId == perimeter.Id, cancellationToken).ConfigureAwait(false);
        return mapper.Map<IReadOnlyList<AccountMappingDto>>(rows.OrderBy(m => m.SourceAccountCode, StringComparer.Ordinal).ToList());
    }
}

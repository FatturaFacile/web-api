// <copyright file="ListLetterheadProfilesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.PrintDesigner;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Handles <see cref="ListLetterheadProfilesQuery"/>.</summary>
/// <param name="profiles">The letterhead profiles.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListLetterheadProfilesQueryHandler(IRepository<TenantLetterheadProfile> profiles, IMapper mapper)
    : IRequestHandler<ListLetterheadProfilesQuery, IReadOnlyList<PrintLetterheadProfileDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<PrintLetterheadProfileDto>> Handle(ListLetterheadProfilesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<PrintLetterheadProfileDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var rows = await profiles.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderByDescending(p => p.IsDefault).ThenBy(p => p.BrandName, StringComparer.OrdinalIgnoreCase).ThenBy(p => p.Id).Select(mapper.Map<PrintLetterheadProfileDto>)];
    }
}

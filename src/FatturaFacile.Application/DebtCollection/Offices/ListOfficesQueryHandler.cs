// <copyright file="ListOfficesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DebtCollection.Offices;

/// <summary>Handles <see cref="ListOfficesQuery"/>.</summary>
/// <param name="offices">The offices.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListOfficesQueryHandler(IRepository<EnforcementOffice> offices, IMapper mapper)
    : IRequestHandler<ListOfficesQuery, IReadOnlyList<EnforcementOfficeDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<EnforcementOfficeDto>> Handle(ListOfficesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<EnforcementOfficeDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var found = await offices.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        return [.. found.OrderBy(o => o.Canton, StringComparer.Ordinal).ThenBy(o => o.Name, StringComparer.Ordinal).Select(mapper.Map<EnforcementOfficeDto>)];
    }
}

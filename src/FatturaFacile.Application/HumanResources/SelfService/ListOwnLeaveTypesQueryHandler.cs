// <copyright file="ListOwnLeaveTypesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.SelfService;

/// <summary>Handles <see cref="ListOwnLeaveTypesQuery"/>.</summary>
/// <param name="own">The own employee.</param>
/// <param name="types">The leave types.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListOwnLeaveTypesQueryHandler(OwnEmployee own, IRepository<LeaveType> types, IMapper mapper)
    : IRequestHandler<ListOwnLeaveTypesQuery, IReadOnlyList<OwnLeaveTypeDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<OwnLeaveTypeDto>> Handle(ListOwnLeaveTypesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<OwnLeaveTypeDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        _ = await own.GetAsync(cancellationToken).ConfigureAwait(false);
        var found = await types.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return [.. found.OrderBy(x => x.Code, StringComparer.Ordinal).Select(mapper.Map<OwnLeaveTypeDto>)];
    }
}

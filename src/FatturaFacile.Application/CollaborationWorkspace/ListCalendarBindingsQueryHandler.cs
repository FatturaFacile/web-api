// <copyright file="ListCalendarBindingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.CollaborationWorkspace;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Handles <see cref="ListCalendarBindingsQuery"/>.</summary>
/// <param name="bindings">The bindings.</param>
/// <param name="caller">The member and company of the request.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListCalendarBindingsQueryHandler(IRepository<CalendarSyncBinding> bindings, WorkspaceCaller caller, IMapper mapper)
    : IRequestHandler<ListCalendarBindingsQuery, IReadOnlyList<CalendarBindingDto>>
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<CalendarBindingDto>> Handle(ListCalendarBindingsQuery request, CancellationToken cancellationToken)
    {
        var userId = caller.GetUserId();
        var rows = await bindings.ListAsync(b => b.UserId == userId, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(b => b.CreatedAt).ThenBy(b => b.Id).Select(mapper.Map<CalendarBindingDto>)];
    }
}

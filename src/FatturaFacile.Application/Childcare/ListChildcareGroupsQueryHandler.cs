// <copyright file="ListChildcareGroupsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Handles <see cref="ListChildcareGroupsQuery"/>.</summary>
/// <param name="gate">The areas of the module.</param>
/// <param name="groups">The groups.</param>
/// <param name="children">The children.</param>
public sealed class ListChildcareGroupsQueryHandler(
    ChildcareAccessGate gate,
    IRepository<ChildcareGroup> groups,
    IRepository<ChildcareChild> children)
    : IRequestHandler<ListChildcareGroupsQuery, IReadOnlyList<ChildcareGroupDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ChildcareGroupDto>> Handle(ListChildcareGroupsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<ChildcareGroupDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        await gate.RequireCareAsync(cancellationToken).ConfigureAwait(false);
        var all = await groups.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var active = await children.ListAsync(c => c.Status == ChildcareChildStatuses.Active && c.GroupId != null, cancellationToken).ConfigureAwait(false);
        var counts = active.GroupBy(c => c.GroupId!.Value).ToDictionary(g => g.Key, g => g.Count());
        return
        [
            .. all.OrderBy(g => g.Name, StringComparer.OrdinalIgnoreCase).Select(g =>
            {
                var count = counts.GetValueOrDefault(g.Id);
                int? left = g.Capacity > 0 ? Math.Max(0, g.Capacity - count) : null;
                return new ChildcareGroupDto(g.Id, g.Name, g.Capacity, count, left, g.CreatedAt, g.UpdatedAt);
            }),
        ];
    }
}

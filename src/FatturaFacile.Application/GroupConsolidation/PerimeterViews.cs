// <copyright file="PerimeterViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.GroupConsolidation;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Loads and presents the perimeters.</summary>
/// <param name="perimeters">The perimeters.</param>
/// <param name="nodes">The nodes.</param>
/// <param name="mapper">The mapper.</param>
public sealed class PerimeterViews(IRepository<GroupPerimeter> perimeters, IRepository<OwnershipNode> nodes, IMapper mapper)
{
    /// <summary>Sends a perimeter back to draft after a change of its figures: the earlier results no longer apply.</summary>
    /// <param name="perimeter">The perimeter.</param>
    public static void Invalidate(GroupPerimeter perimeter)
    {
        ArgumentNullException.ThrowIfNull(perimeter);
        perimeter.Status = GroupConsolidationVocabulary.StatusDraft;
        perimeter.ExecutedAt = null;
    }

    /// <summary>Loads a perimeter.</summary>
    /// <param name="id">The perimeter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The perimeter found.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The perimeter does not exist.</exception>
    public async Task<GroupPerimeter> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await perimeters.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw GroupConsolidationErrors.PerimeterNotFound();

    /// <summary>Loads a perimeter that accepts changes.</summary>
    /// <param name="id">The perimeter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The open perimeter.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">The perimeter is finalized.</exception>
    public async Task<GroupPerimeter> RequireOpenAsync(Guid id, CancellationToken cancellationToken)
    {
        var perimeter = await RequireAsync(id, cancellationToken).ConfigureAwait(false);
        return string.Equals(perimeter.Status, GroupConsolidationVocabulary.StatusFinalized, StringComparison.Ordinal)
            ? throw GroupConsolidationErrors.PerimeterFinalized()
            : perimeter;
    }

    /// <summary>Presents one perimeter.</summary>
    /// <param name="perimeter">The perimeter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view.</returns>
    public async Task<PerimeterDto> ViewAsync(GroupPerimeter perimeter, CancellationToken cancellationToken)
    {
        var views = await WithCountsAsync([mapper.Map<PerimeterDto>(perimeter)], cancellationToken).ConfigureAwait(false);
        return views[0];
    }

    /// <summary>Adds the number of entities to the views.</summary>
    /// <param name="views">The views.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The completed views.</returns>
    public Task<IReadOnlyList<PerimeterDto>> WithCountsAsync(IReadOnlyList<PerimeterDto> views, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(views);
        return CountedAsync(views, cancellationToken);
    }

    private async Task<IReadOnlyList<PerimeterDto>> CountedAsync(IReadOnlyList<PerimeterDto> views, CancellationToken cancellationToken)
    {
        Guid[] ids = [.. views.Select(v => v.Id)];
        var rows = await nodes.ListAsync(n => ids.Contains(n.PerimeterId), cancellationToken).ConfigureAwait(false);
        var counts = rows.GroupBy(n => n.PerimeterId).ToDictionary(g => g.Key, g => g.Count());
        return [.. views.Select(v => v with { NodesCount = counts.GetValueOrDefault(v.Id) })];
    }
}

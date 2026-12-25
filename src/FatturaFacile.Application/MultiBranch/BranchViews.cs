// <copyright file="BranchViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.MultiBranch;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Builds the views of the branches, with the codes of their separate activities.</summary>
/// <param name="activities">The separate activities.</param>
/// <param name="mapper">The mapper.</param>
public sealed class BranchViews(IRepository<SeparateVatActivityArt36> activities, IMapper mapper)
{
    /// <summary>Gets the view of a branch.</summary>
    /// <param name="branch">The branch.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view.</returns>
    public Task<CompanyBranchDto> ViewAsync(Branch branch, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(branch);
        return ViewCoreAsync(branch, cancellationToken);
    }

    /// <summary>Fills the codes of the separate activities of the views.</summary>
    /// <param name="views">The views.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The completed views.</returns>
    public Task<IReadOnlyList<CompanyBranchDto>> WithActivityCodesAsync(IReadOnlyList<CompanyBranchDto> views, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(views);
        return WithActivityCodesCoreAsync(views, cancellationToken);
    }

    private async Task<CompanyBranchDto> ViewCoreAsync(Branch branch, CancellationToken cancellationToken)
    {
        var views = await WithActivityCodesAsync([mapper.Map<CompanyBranchDto>(branch)], cancellationToken).ConfigureAwait(false);
        return views[0];
    }

    private async Task<IReadOnlyList<CompanyBranchDto>> WithActivityCodesCoreAsync(IReadOnlyList<CompanyBranchDto> views, CancellationToken cancellationToken)
    {
        var ids = views.Where(v => v.SeparateVatActivityArt36Id is not null).Select(v => v.SeparateVatActivityArt36Id!.Value).Distinct().ToList();
        if (ids.Count == 0)
        {
            return views;
        }

        var found = await activities.ListAsync(a => ids.Contains(a.Id), cancellationToken).ConfigureAwait(false);
        var codes = found.ToDictionary(a => a.Id, a => a.ActivityCode);
        return [.. views.Select(v => v.SeparateVatActivityArt36Id is { } id ? v with { SeparateVatActivityCode = codes.GetValueOrDefault(id) } : v)];
    }
}

// <copyright file="SequenceViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.MultiBranch;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Builds the views of the sequences, with the codes of their branches and activities and the printed numbers.</summary>
/// <param name="branches">The branches.</param>
/// <param name="activities">The separate activities.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SequenceViews(IRepository<Branch> branches, IRepository<SeparateVatActivityArt36> activities, IMapper mapper)
{
    /// <summary>Gets the view of a sequence.</summary>
    /// <param name="sequence">The sequence.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view.</returns>
    public async Task<SectionalSequenceDto> ViewAsync(SectionalDocumentSequence sequence, CancellationToken cancellationToken)
    {
        var views = await CompleteAsync([mapper.Map<SectionalSequenceDto>(sequence)], cancellationToken).ConfigureAwait(false);
        return views[0];
    }

    /// <summary>Fills the codes and the printed numbers of the views.</summary>
    /// <param name="views">The views.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The completed views.</returns>
    public Task<IReadOnlyList<SectionalSequenceDto>> CompleteAsync(IReadOnlyList<SectionalSequenceDto> views, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(views);
        return CompleteCoreAsync(views, cancellationToken);
    }

    private async Task<IReadOnlyList<SectionalSequenceDto>> CompleteCoreAsync(IReadOnlyList<SectionalSequenceDto> views, CancellationToken cancellationToken)
    {
        var branchIds = views.Select(v => v.BranchId).Distinct().ToList();
        var activityIds = views.Where(v => v.SeparateVatActivityArt36Id is not null).Select(v => v.SeparateVatActivityArt36Id!.Value).Distinct().ToList();
        var branchCodes = (await branches.ListAsync(b => branchIds.Contains(b.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(b => b.Id, b => b.BranchCode);
        var activityCodes = activityIds.Count == 0
            ? []
            : (await activities.ListAsync(a => activityIds.Contains(a.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(a => a.Id, a => a.ActivityCode);
        return
        [
            .. views.Select(v =>
            {
                var branch = branchCodes.GetValueOrDefault(v.BranchId);
                var activity = v.SeparateVatActivityArt36Id is { } id ? activityCodes.GetValueOrDefault(id) : null;
                return v with
                {
                    BranchCode = branch,
                    ActivityCode = activity,
                    LastFormattedNumber = SequencePattern.TryRender(v.PrefixPattern, v.FiscalYear, branch, activity, v.CurrentLastNumber, v.PaddingLength),
                    NextFormattedNumber = SequencePattern.TryRender(v.PrefixPattern, v.FiscalYear, branch, activity, v.CurrentLastNumber + 1L, v.PaddingLength),
                };
            }),
        ];
    }
}

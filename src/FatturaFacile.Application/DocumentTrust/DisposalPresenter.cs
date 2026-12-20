// <copyright file="DisposalPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Builds the views of the disposal proposals and of the disposals.</summary>
/// <param name="packages">The packages.</param>
/// <param name="mapper">The mapper.</param>
public sealed class DisposalPresenter(IRepository<PreservationPackage> packages, IMapper mapper)
{
    /// <summary>Presents proposals with the name of their package.</summary>
    /// <param name="rows">The proposals.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The views, in the order of the proposals.</returns>
    public Task<IReadOnlyList<DisposalProposalDto>> ProposalsAsync(IReadOnlyList<PreservationDisposalProposal> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return ProposalsCoreAsync(rows, cancellationToken);
    }

    /// <summary>Presents one proposal.</summary>
    /// <param name="row">The proposal.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view.</returns>
    public async Task<DisposalProposalDto> ProposalAsync(PreservationDisposalProposal row, CancellationToken cancellationToken) =>
        (await ProposalsAsync([row], cancellationToken).ConfigureAwait(false))[0];

    /// <summary>Presents a disposal with the files it destroyed.</summary>
    /// <param name="row">The disposal.</param>
    /// <returns>The view.</returns>
    public DisposalDto Disposal(PreservationDisposal row)
    {
        ArgumentNullException.ThrowIfNull(row);
        return mapper.Map<DisposalDto>(row) with { Files = PreservationJson.ReadFiles(row.FilesJson) };
    }

    private async Task<IReadOnlyList<DisposalProposalDto>> ProposalsCoreAsync(IReadOnlyList<PreservationDisposalProposal> rows, CancellationToken cancellationToken)
    {
        var ids = rows.Select(r => r.PackageId).Distinct().ToArray();
        var names = ids.Length == 0
            ? []
            : (await packages.ListAsync(p => ids.Contains(p.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(p => p.Id, p => p.Name);
        return [.. rows.Select(r => mapper.Map<DisposalProposalDto>(r) with { PackageName = names.GetValueOrDefault(r.PackageId) })];
    }
}

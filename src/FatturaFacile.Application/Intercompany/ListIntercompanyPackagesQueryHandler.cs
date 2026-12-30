// <copyright file="ListIntercompanyPackagesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Handles <see cref="ListIntercompanyPackagesQuery"/>.
/// </summary>
/// <param name="access">The run access.</param>
/// <param name="packages">The packages.</param>
/// <param name="presenter">The presenter.</param>
public sealed class ListIntercompanyPackagesQueryHandler(
    IntercompanyRunAccess access,
    IRepository<IntercompanyConsolidationPackage> packages,
    IntercompanyPackages presenter)
    : IRequestHandler<ListIntercompanyPackagesQuery, IReadOnlyList<IntercompanyPackageDto>>
{
    /// <inheritdoc />
    public Task<IReadOnlyList<IntercompanyPackageDto>> Handle(ListIntercompanyPackagesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<IntercompanyPackageDto>> HandleCoreAsync(ListIntercompanyPackagesQuery request, CancellationToken cancellationToken)
    {
        var (run, _) = await access.GetAsync(request.RunId, cancellationToken).ConfigureAwait(false);
        var rows = await packages.ListAsync(p => p.RunId == run.Id, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderByDescending(p => p.GeneratedAt).ThenByDescending(p => p.Id).Select(p => presenter.Present(p, withPayload: false))];
    }
}

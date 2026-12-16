// <copyright file="GetMaintenanceSummaryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Maintenance;

/// <summary>
/// Handles <see cref="GetMaintenanceSummaryQuery"/>. The totals come from the work orders of the asset, which belong to slice T1-103:
/// until then an asset has none and every figure is zero (the mean times are empty).
/// </summary>
/// <param name="assets">The assets.</param>
public sealed class GetMaintenanceSummaryQueryHandler(IRepository<ManagedAsset> assets)
    : IRequestHandler<GetMaintenanceSummaryQuery, MaintenanceSummaryDto>
{
    /// <inheritdoc/>
    public Task<MaintenanceSummaryDto> Handle(GetMaintenanceSummaryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MaintenanceSummaryDto> HandleCoreAsync(GetMaintenanceSummaryQuery request, CancellationToken cancellationToken)
    {
        var exists = await assets.AnyAsync(a => a.Id == request.AssetId, cancellationToken).ConfigureAwait(false);
        return exists ? new MaintenanceSummaryDto { AssetId = request.AssetId } : throw AssetManagementErrors.AssetNotFound();
    }
}

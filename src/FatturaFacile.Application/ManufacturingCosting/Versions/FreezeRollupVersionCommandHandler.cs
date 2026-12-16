// <copyright file="FreezeRollupVersionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ManufacturingCosting.Common;
using FatturaFacile.Application.ManufacturingCosting.Structure;
using FatturaFacile.Domain.ManufacturingCosting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ManufacturingCosting.Versions;

/// <summary>Handles <see cref="FreezeRollupVersionCommand"/>.</summary>
/// <param name="access">The approval rights.</param>
/// <param name="store">The versions.</param>
/// <param name="versions">The repository.</param>
/// <param name="breakdowns">The item summaries.</param>
/// <param name="source">The production structure.</param>
/// <param name="currentUser">The signed-in user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class FreezeRollupVersionCommandHandler(CostingApprovalAccess access, RollupVersionStore store, IRepository<StandardCostRollupVersion> versions, IRepository<StandardCostItemBreakdown> breakdowns, IProductionStructureSource source, ICurrentUserService currentUser, TimeProvider clock, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<FreezeRollupVersionCommand, RollupVersionDto>
{
    /// <inheritdoc/>
    public Task<RollupVersionDto> Handle(FreezeRollupVersionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static decimal Round(decimal value) => Math.Round(value, 4, MidpointRounding.AwayFromZero);

    private async Task<RollupVersionDto> HandleCoreAsync(FreezeRollupVersionCommand request, CancellationToken cancellationToken)
    {
        await access.EnsureAllowedAsync(cancellationToken).ConfigureAwait(false);
        var version = await store.FindAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(version.Status, CostingContract.Simulated, StringComparison.Ordinal))
        {
            throw CostingErrors.VersionFrozen(version.Code);
        }

        if (version.ItemsCount < 1)
        {
            throw CostingErrors.VersionNotCalculated(version.Code);
        }

        // One active version per fiscal year, none overlapping another one.
        var active = await versions.ListAsync(v => v.Status == CostingContract.FrozenActive && v.Id != version.Id, cancellationToken).ConfigureAwait(false);
        var clash = active.FirstOrDefault(v => v.FiscalYear == version.FiscalYear
            || (v.EffectiveFrom <= (version.EffectiveTo ?? DateOnly.MaxValue) && version.EffectiveFrom <= (v.EffectiveTo ?? DateOnly.MaxValue)));
        if (clash is not null)
        {
            throw CostingErrors.ActiveVersionExists(clash.Code, version.FiscalYear);
        }

        version.Status = CostingContract.FrozenActive;
        version.FrozenAt = clock.GetUtcNow().UtcDateTime;
        version.FrozenBy = currentUser.UserId;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await PublishAsync(version, cancellationToken).ConfigureAwait(false);
        return mapper.Map<RollupVersionDto>(version);
    }

    private async Task PublishAsync(StandardCostRollupVersion version, CancellationToken cancellationToken)
    {
        var costs = new List<PublishedStandardCost>();
        foreach (var line in await breakdowns.ListAsync(b => b.RollupVersionId == version.Id, cancellationToken).ConfigureAwait(false))
        {
            var item = await source.FindItemAsync(line.MfgItemId, cancellationToken).ConfigureAwait(false);
            if (item is null || (!line.IsManufactured && item.IsPurchased))
            {
                continue;
            }

            // The secondary output credit reduces every bucket in proportion, so the buckets stay positive and add up to the net cost.
            var total = Round(line.TotalStandardUnitCost);
            var gross = line.ComponentMaterialCost + line.DirectLaborCost + line.MachineRunAndSetupCost + line.SubcontractingCost + line.ManufacturingOverheadSurcharge;
            var factor = gross > 0m ? total / gross : 1m;
            costs.Add(new PublishedStandardCost(
                line.MfgItemId,
                Round(line.ComponentMaterialCost * factor),
                Round(line.DirectLaborCost * factor),
                Round((line.MachineRunAndSetupCost + line.ManufacturingOverheadSurcharge) * factor),
                Round(line.SubcontractingCost * factor),
                total,
                version.Code));
        }

        await source.PublishStandardCostsAsync(costs, cancellationToken).ConfigureAwait(false);
    }
}

// <copyright file="AllocateCustomsConsolidationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Customs.Consolidations;

/// <summary>Handles <see cref="AllocateCustomsConsolidationCommand"/>.</summary>
/// <param name="consolidations">The consolidations.</param>
/// <param name="dossiers">The dossiers.</param>
/// <param name="charges">The charges.</param>
/// <param name="tenantLock">The lock that keeps the freight from being shared twice.</param>
/// <param name="tenantProvider">The active company.</param>
/// <param name="clock">The clock.</param>
public sealed class AllocateCustomsConsolidationCommandHandler(
    CustomsConsolidationStore consolidations,
    IRepository<CustomsDossier> dossiers,
    IRepository<CustomsDossierCharge> charges,
    ISdiProgressiveSequence tenantLock,
    ITenantProvider tenantProvider,
    IDateTimeProvider clock)
    : IRequestHandler<AllocateCustomsConsolidationCommand, IReadOnlyList<CustomsConsolidationShareDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CustomsConsolidationShareDto>> Handle(AllocateCustomsConsolidationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<CustomsConsolidationShareDto>> HandleCoreAsync(AllocateCustomsConsolidationCommand request, CancellationToken cancellationToken)
    {
        await tenantLock.LockAsync(tenantProvider.TenantId.GetValueOrDefault(), cancellationToken).ConfigureAwait(false);
        var consolidation = await consolidations.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        CustomsConsolidationStore.EnsureOpen(consolidation);
        Guid? id = consolidation.Id;
        var carried = (await dossiers.ListAsync(d => d.ConsolidationId == id, cancellationToken).ConfigureAwait(false))
            .OrderBy(d => d.DossierNumber, StringComparer.Ordinal)
            .ToList();
        if (carried.Sum(d => d.GrossWeightKg) <= 0)
        {
            throw CustomsErrors.ConsolidationWithoutWeight();
        }

        if (carried.Exists(d => !string.Equals(d.Currency, consolidation.Currency, StringComparison.Ordinal)))
        {
            throw CustomsErrors.ConsolidationCurrencyMismatch();
        }

        var shares = CustomsFreightAllocation.Split(consolidation.FreightCost, [.. carried.Select(d => d.GrossWeightKg)]);
        var result = new List<CustomsConsolidationShareDto>(carried.Count);
        foreach (var (dossier, share) in carried.Zip(shares))
        {
            await charges.AddAsync(
                new CustomsDossierCharge
                {
                    DossierId = dossier.Id,
                    Kind = CustomsChargeKinds.Cost,
                    Category = CustomsChargeCategories.Freight,
                    IsDirect = true,
                    Description = $"Groupage {consolidation.Reference}",
                    Amount = share,
                    Currency = consolidation.Currency,
                    ConsolidationId = consolidation.Id,
                },
                cancellationToken).ConfigureAwait(false);
            result.Add(new CustomsConsolidationShareDto(dossier.Id, share));
        }

        consolidation.AllocatedAt = clock.UtcNow;
        consolidation.Status = CustomsConsolidationStatuses.Allocated;
        return result;
    }
}

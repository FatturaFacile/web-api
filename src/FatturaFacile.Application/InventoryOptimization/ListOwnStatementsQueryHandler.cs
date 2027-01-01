// <copyright file="ListOwnStatementsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.InventoryOptimization;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The list own statements query handler.</summary>
/// <param name="allocations">The allocations.</param>
/// <param name="runs">The runs.</param>
/// <param name="consortia">The consortia.</param>
/// <param name="views">The views.</param>
/// <param name="tenantProvider">The tenant provider.</param>
public sealed class ListOwnStatementsQueryHandler(
    ICrossTenantReader<ConsortiumAllocation> allocations,
    ICrossTenantReader<ConsortiumRun> runs,
    ICrossTenantReader<PurchasingConsortium> consortia,
    ConsortiumViews views,
    ITenantProvider tenantProvider) : IRequestHandler<ListOwnStatementsQuery, IReadOnlyList<OwnStatementDto>>
{
    /// <summary>Runs the handle operation.</summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<IReadOnlyList<OwnStatementDto>> Handle(ListOwnStatementsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<OwnStatementDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var company = tenantProvider.TenantId.GetValueOrDefault();
        var mine = await allocations.ListAsync(a => a.MemberTenantId == company, cancellationToken).ConfigureAwait(false);
        var runIds = mine.Select(a => a.RunId).Distinct().ToArray();
        var visible = await runs
            .ListAsync(r => runIds.Contains(r.Id) && (r.Status == OptimizationVocabulary.RunApproved || r.Status == OptimizationVocabulary.RunOrdered), cancellationToken)
            .ConfigureAwait(false);
        var consortiumIds = visible.Select(r => r.ConsortiumId).Distinct().ToArray();
        var owners = (await consortia.ListAsync(c => consortiumIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        var names = await views.NamesAsync([.. owners.Values.Where(c => c.TenantId != null).Select(c => c.TenantId!.Value)], cancellationToken).ConfigureAwait(false);
        var result = new List<OwnStatementDto>();
        foreach (var run in visible.OrderByDescending(r => r.RunDate).ThenBy(r => r.Id))
        {
            if (!owners.TryGetValue(run.ConsortiumId, out var consortium))
            {
                continue;
            }

            var own = mine.Where(a => a.RunId == run.Id).ToList();
            var baseAmount = own.Sum(a => a.BaseAmount);
            var amount = own.Sum(a => a.Amount);
            var coordinator = consortium.TenantId is { } id ? names.GetValueOrDefault(id) : null;
            result.Add(new OwnStatementDto(run.Id, consortium.Code, consortium.Name, coordinator, run.RunDate, run.Status, run.Currency, own.Sum(a => a.DemandQuantity), baseAmount, amount, baseAmount - amount));
        }

        return result;
    }
}

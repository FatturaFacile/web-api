// <copyright file="ConsortiumViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.InventoryOptimization;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The consortium views.</summary>
/// <param name="tenants">The tenants.</param>
/// <param name="consortia">The consortia.</param>
/// <param name="members">The members.</param>
/// <param name="priceBreaks">The price breaks.</param>
/// <param name="runLines">The run lines.</param>
public sealed class ConsortiumViews(
    IRepository<Tenant> tenants,
    IRepository<PurchasingConsortium> consortia,
    IRepository<ConsortiumMember> members,
    IRepository<ConsortiumPriceBreak> priceBreaks,
    IRepository<ConsortiumRunLine> runLines)
{
    /// <summary>Runs the member operation.</summary>
    /// <param name="m">The m.</param>
    /// <param name="consortium">The consortium.</param>
    /// <param name="names">The names.</param>
    /// <returns>The result.</returns>
    public static ConsortiumMemberDto Member(ConsortiumMember m, PurchasingConsortium? consortium, IReadOnlyDictionary<Guid, string> names)
    {
        ArgumentNullException.ThrowIfNull(m);
        ArgumentNullException.ThrowIfNull(names);
        return new ConsortiumMemberDto(m.Id, m.ConsortiumId, consortium?.Code, consortium?.Name, m.MemberTenantId, names.GetValueOrDefault(m.MemberTenantId), m.Status, m.SharePct, m.IsCoordinator, m.InvitedAt, m.ConsentedAt, m.WithdrawnAt);
    }

    /// <summary>Runs the run operation.</summary>
    /// <param name="r">The r.</param>
    /// <param name="lines">The lines.</param>
    /// <returns>The result.</returns>
    public static ConsortiumRunDto Run(ConsortiumRun r, IReadOnlyList<RunLineDto>? lines)
    {
        ArgumentNullException.ThrowIfNull(r);
        return new ConsortiumRunDto(r.Id, r.ConsortiumId, r.RunDate, r.Status, r.AllocationMethod, r.Currency, r.ItemsCount, r.MembersCount, r.TotalQuantity, r.BaseAmount, r.TotalAmount, r.SavingsAmount, r.PurchaseRequisitionId, r.PurchaseRequisitionNumber, r.ApprovedAt, r.OrderedAt, r.CreatedAt, lines);
    }

    /// <summary>Runs the names async operation.</summary>
    /// <param name="tenantIds">The tenant ids.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<IReadOnlyDictionary<Guid, string>> NamesAsync(IReadOnlyCollection<Guid> tenantIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(tenantIds);
        return ReadNamesAsync(tenantIds, cancellationToken);
    }

    /// <summary>Runs the require async operation.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    /// <exception cref="EntityNotFoundException">The consortium does not exist.</exception>
    public async Task<PurchasingConsortium> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await consortia.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw OptimizationErrors.NotFound("consortium_not_found");

    /// <summary>Runs the consortium async operation.</summary>
    /// <param name="consortium">The consortium.</param>
    /// <param name="withPriceBreaks">The with price breaks.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<ConsortiumDto> ConsortiumAsync(PurchasingConsortium consortium, bool withPriceBreaks, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(consortium);
        return ReadConsortiumAsync(consortium, withPriceBreaks, cancellationToken);
    }

    /// <summary>Runs the run with lines async operation.</summary>
    /// <param name="run">The run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<ConsortiumRunDto> RunWithLinesAsync(ConsortiumRun run, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        return ReadRunAsync(run, cancellationToken);
    }

    private async Task<IReadOnlyDictionary<Guid, string>> ReadNamesAsync(IReadOnlyCollection<Guid> tenantIds, CancellationToken cancellationToken)
    {
        var ids = tenantIds.Distinct().ToArray();
        return (await tenants.ListAsync(t => ids.Contains(t.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(t => t.Id, t => t.Name);
    }

    private async Task<ConsortiumDto> ReadConsortiumAsync(PurchasingConsortium consortium, bool withPriceBreaks, CancellationToken cancellationToken)
    {
        var own = await members.ListAsync(m => m.ConsortiumId == consortium.Id, cancellationToken).ConfigureAwait(false);
        var names = await NamesAsync([.. own.Select(m => m.MemberTenantId)], cancellationToken).ConfigureAwait(false);
        var breaks = withPriceBreaks
            ? await priceBreaks.ListAsync(b => b.ConsortiumId == consortium.Id, cancellationToken).ConfigureAwait(false)
            : [];
        return new ConsortiumDto(
            consortium.Id,
            consortium.Code,
            consortium.Name,
            consortium.SupplierId,
            consortium.Currency,
            consortium.AllocationMethod,
            consortium.Status,
            consortium.Notes,
            [.. own.OrderByDescending(m => m.IsCoordinator).ThenBy(m => m.CreatedAt).Select(m => Member(m, consortium, names))],
            [.. breaks.OrderBy(b => b.ItemSku, StringComparer.Ordinal).ThenBy(b => b.MinQuantity).Select(b => new PriceBreakDto(b.Id, b.ItemSku, b.MinQuantity, b.UnitPrice))],
            consortium.CreatedAt);
    }

    private async Task<ConsortiumRunDto> ReadRunAsync(ConsortiumRun run, CancellationToken cancellationToken)
    {
        var lines = await runLines.ListAsync(l => l.RunId == run.Id, cancellationToken).ConfigureAwait(false);
        return Run(run, [.. lines.OrderBy(l => l.ItemSku, StringComparer.Ordinal).Select(l => new RunLineDto(l.Id, l.ItemSku, l.ItemName, l.TotalQuantity, l.BaseUnitPrice, l.UnitPrice, l.PriceBreakMinQuantity, l.BaseAmount, l.TotalAmount))]);
    }
}

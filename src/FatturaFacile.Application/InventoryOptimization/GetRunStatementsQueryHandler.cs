// <copyright file="GetRunStatementsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.InventoryOptimization;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The get run statements query handler.</summary>
/// <param name="runs">The runs.</param>
/// <param name="runLines">The run lines.</param>
/// <param name="allocations">The allocations.</param>
/// <param name="views">The views.</param>
public sealed class GetRunStatementsQueryHandler(
    IRepository<ConsortiumRun> runs,
    IRepository<ConsortiumRunLine> runLines,
    IRepository<ConsortiumAllocation> allocations,
    ConsortiumViews views) : IRequestHandler<GetRunStatementsQuery, IReadOnlyList<MemberStatementDto>>
{
    /// <summary>Runs the handle operation.</summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<IReadOnlyList<MemberStatementDto>> Handle(GetRunStatementsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static MemberStatementDto Statement(Guid company, IReadOnlyList<ConsortiumAllocation> rows, IReadOnlyDictionary<Guid, ConsortiumRunLine> lines, string? name)
    {
        var baseAmount = rows.Sum(a => a.BaseAmount);
        var amount = rows.Sum(a => a.Amount);
        var detail = rows.Where(a => lines.ContainsKey(a.RunLineId))
            .Select(a => (Line: lines[a.RunLineId], Allocation: a))
            .OrderBy(p => p.Line.ItemSku, StringComparer.Ordinal)
            .Select(p => new StatementLineDto(p.Line.ItemSku, p.Line.ItemName, p.Allocation.DemandQuantity, p.Line.UnitPrice, p.Allocation.BaseAmount, p.Allocation.Amount))
            .ToList();
        return new MemberStatementDto(company, name, rows.Sum(a => a.DemandQuantity), baseAmount, amount, baseAmount - amount, detail);
    }

    private async Task<IReadOnlyList<MemberStatementDto>> HandleCoreAsync(GetRunStatementsQuery request, CancellationToken cancellationToken)
    {
        var run = await runs.GetByIdAsync(request.RunId, cancellationToken).ConfigureAwait(false) ?? throw OptimizationErrors.NotFound("consortium_run_not_found");
        var lines = (await runLines.ListAsync(l => l.RunId == run.Id, cancellationToken).ConfigureAwait(false)).ToDictionary(l => l.Id);
        var rows = await allocations.ListAsync(a => a.RunId == run.Id, cancellationToken).ConfigureAwait(false);
        var names = await views.NamesAsync([.. rows.Select(a => a.MemberTenantId)], cancellationToken).ConfigureAwait(false);
        var statements = rows.GroupBy(a => a.MemberTenantId)
            .Select(g => Statement(g.Key, [.. g], lines, names.GetValueOrDefault(g.Key)))
            .OrderBy(s => s.MemberName, StringComparer.Ordinal);
        return [.. statements];
    }
}

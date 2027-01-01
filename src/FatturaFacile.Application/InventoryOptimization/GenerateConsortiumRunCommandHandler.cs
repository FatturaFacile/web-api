// <copyright file="GenerateConsortiumRunCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.TransferPricing;
using FatturaFacile.Domain.InventoryOptimization;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The generate consortium run command handler.</summary>
/// <param name="members">The members.</param>
/// <param name="priceBreaks">The price breaks.</param>
/// <param name="runs">The runs.</param>
/// <param name="runLines">The run lines.</param>
/// <param name="allocations">The allocations.</param>
/// <param name="collector">The collector.</param>
/// <param name="views">The views.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GenerateConsortiumRunCommandHandler(
    IRepository<ConsortiumMember> members,
    IRepository<ConsortiumPriceBreak> priceBreaks,
    IRepository<ConsortiumRun> runs,
    IRepository<ConsortiumRunLine> runLines,
    IRepository<ConsortiumAllocation> allocations,
    ConsortiumDemandCollector collector,
    ConsortiumViews views,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<GenerateConsortiumRunCommand, ConsortiumRunDto>
{
    /// <summary>Runs the handle operation.</summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<ConsortiumRunDto> Handle(GenerateConsortiumRunCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static decimal[] Weights(string method, IReadOnlyList<ConsortiumDemand> demand, IReadOnlyDictionary<Guid, decimal> shares, IReadOnlyList<Guid> companies) =>
        [.. companies.Select(company => Weight(method, demand.FirstOrDefault(d => d.MemberTenantId == company), shares.GetValueOrDefault(company)))];

    private static decimal Weight(string method, ConsortiumDemand? own, decimal share) => method switch
    {
        OptimizationVocabulary.ByValue => own?.Value ?? 0m,
        OptimizationVocabulary.ByFixedShare => share,
        _ => own?.Quantity ?? 0m,
    };

    private static void EnsureShares(string method, IReadOnlyDictionary<Guid, decimal> shares)
    {
        var total = shares.Values.Sum();
        if (string.Equals(method, OptimizationVocabulary.ByFixedShare, StringComparison.Ordinal) && Math.Abs(total - 100m) > 0.01m)
        {
            throw OptimizationErrors.Rule("consortium_shares_invalid", ("total", total.ToString("0.####", CultureInfo.InvariantCulture)));
        }
    }

    private static ConsortiumRunLine Line(ConsortiumRun run, string sku, IReadOnlyList<ConsortiumDemand> demand, IReadOnlyList<ConsortiumPriceBreak> breaks)
    {
        var quantity = demand.Sum(d => d.Quantity);
        var value = demand.Sum(d => d.Value);
        var basePrice = quantity > 0m ? Math.Round(value / quantity, 4, MidpointRounding.AwayFromZero) : 0m;
        var reached = ConsortiumPricing.Resolve(sku, quantity, breaks);
        var price = reached?.UnitPrice ?? basePrice;
        return new ConsortiumRunLine
        {
            CreatedAt = run.CreatedAt,
            RunId = run.Id,
            ItemSku = sku,
            ItemName = demand[0].Name,
            TotalQuantity = Math.Round(quantity, 4, MidpointRounding.AwayFromZero),
            BaseUnitPrice = basePrice,
            UnitPrice = price,
            PriceBreakMinQuantity = reached?.MinQuantity,
            BaseAmount = Math.Round(value, 2, MidpointRounding.AwayFromZero),
            TotalAmount = Math.Round(quantity * price, 2, MidpointRounding.AwayFromZero),
        };
    }

    private async Task<ConsortiumRunDto> HandleCoreAsync(GenerateConsortiumRunCommand request, CancellationToken cancellationToken)
    {
        var consortium = await views.RequireAsync(request.ConsortiumId, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(consortium.Status, OptimizationVocabulary.ConsortiumActive, StringComparison.Ordinal))
        {
            throw OptimizationErrors.Conflict("consortium_closed");
        }

        var accepted = await members.ListAsync(m => m.ConsortiumId == consortium.Id && m.Status == OptimizationVocabulary.MemberAccepted, cancellationToken).ConfigureAwait(false);
        var shares = accepted.ToDictionary(m => m.MemberTenantId, m => m.SharePct ?? 0m);
        EnsureShares(consortium.AllocationMethod, shares);
        var demand = await collector.CollectAsync([.. shares.Keys], cancellationToken).ConfigureAwait(false);
        if (demand.Count == 0)
        {
            throw OptimizationErrors.Rule("consortium_no_demand");
        }

        var breaks = await priceBreaks.ListAsync(b => b.ConsortiumId == consortium.Id, cancellationToken).ConfigureAwait(false);
        var now = clock.UtcNow;
        var run = new ConsortiumRun
        {
            CreatedAt = now,
            ConsortiumId = consortium.Id,
            RunDate = DateOnly.FromDateTime(now),
            AllocationMethod = consortium.AllocationMethod,
            Currency = consortium.Currency,
        };
        var involved = new HashSet<Guid>();
        foreach (var item in demand.GroupBy(d => d.Sku, StringComparer.Ordinal).OrderBy(g => g.Key, StringComparer.Ordinal))
        {
            var rows = item.ToList();
            var line = Line(run, item.Key, rows, breaks);
            await runLines.AddAsync(line, cancellationToken).ConfigureAwait(false);
            await AllocateAsync(line, rows, shares, run.AllocationMethod, involved, cancellationToken).ConfigureAwait(false);
            run.ItemsCount++;
            run.TotalQuantity += line.TotalQuantity;
            run.BaseAmount += line.BaseAmount;
            run.TotalAmount += line.TotalAmount;
        }

        run.MembersCount = involved.Count;
        run.SavingsAmount = run.BaseAmount - run.TotalAmount;
        await runs.AddAsync(run, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await views.RunWithLinesAsync(run, cancellationToken).ConfigureAwait(false);
    }

    private async Task AllocateAsync(
        ConsortiumRunLine line,
        IReadOnlyList<ConsortiumDemand> demand,
        IReadOnlyDictionary<Guid, decimal> shares,
        string method,
        HashSet<Guid> involved,
        CancellationToken cancellationToken)
    {
        var companies = shares.Keys.Order().ToList();
        var amounts = LargestRemainder.Split(line.TotalAmount, Weights(method, demand, shares, companies));
        var baseAmounts = LargestRemainder.Split(line.BaseAmount, Weights(OptimizationVocabulary.ByValue, demand, shares, companies));
        for (var i = 0; i < companies.Count; i++)
        {
            var quantity = demand.FirstOrDefault(d => d.MemberTenantId == companies[i])?.Quantity ?? 0m;
            if (amounts[i] == 0m && quantity <= 0m)
            {
                continue;
            }

            await allocations.AddAsync(
                new ConsortiumAllocation
                {
                    CreatedAt = line.CreatedAt,
                    RunId = line.RunId,
                    RunLineId = line.Id,
                    MemberTenantId = companies[i],
                    DemandQuantity = Math.Round(quantity, 4, MidpointRounding.AwayFromZero),
                    BaseAmount = baseAmounts[i],
                    Amount = amounts[i],
                },
                cancellationToken).ConfigureAwait(false);
            _ = involved.Add(companies[i]);
        }
    }
}

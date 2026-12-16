// <copyright file="SpreadBudgetAmountCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Budgeting.Lines;

/// <summary>Handles <see cref="SpreadBudgetAmountCommand"/>.</summary>
/// <param name="store">The line store.</param>
/// <param name="lines">The lines.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SpreadBudgetAmountCommandHandler(BudgetLineStore store, IRepository<BudgetLine> lines, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<SpreadBudgetAmountCommand, IReadOnlyList<BudgetLineDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<BudgetLineDto>> Handle(SpreadBudgetAmountCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<BudgetLineDto>> HandleCoreAsync(SpreadBudgetAmountCommand request, CancellationToken cancellationToken)
    {
        var version = await store.OpenDraftAsync(request.VersionId, cancellationToken).ConfigureAwait(false);
        var key = new BudgetLineKey(request.AccountId.Value!.Value, request.CostCenterId.Value, request.ProjectId.Value);
        await store.EnsureDimensionsAsync(key, cancellationToken).ConfigureAwait(false);
        var amounts = BudgetSpread.Spread(
            request.TotalAmount.Value!.Value,
            request.StartPeriod.Value!.Value,
            request.EndPeriod.Value!.Value,
            request.Method.Value!,
            BudgetNumbers.ReadList(version.SeasonalWeightsJson),
            request.Percentages.Value);
        var existing = await store.OfAsync(version.Id, key, cancellationToken).ConfigureAwait(false);
        var written = new List<BudgetLine>(amounts.Count);
        foreach (var (period, amount) in amounts.OrderBy(a => a.Key))
        {
            written.Add(await WriteAsync(existing.FirstOrDefault(l => l.Period == period), version.Id, key, period, amount, request.Notes.Value, cancellationToken).ConfigureAwait(false));
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return [.. written.Select(mapper.Map<BudgetLineDto>)];
    }

    private async Task<BudgetLine> WriteAsync(BudgetLine? current, Guid versionId, BudgetLineKey key, int period, decimal amount, string? notes, CancellationToken cancellationToken)
    {
        var line = current ?? new BudgetLine { VersionId = versionId, AccountId = key.AccountId, CostCenterId = key.CostCenterId, ProjectId = key.ProjectId, Period = period };
        line.Amount = amount;
        line.Quantity = null;
        line.UnitPrice = null;
        line.Notes = notes;
        line.Source = BudgetLineSources.Spread;
        line.DriverId = null;
        if (current is null)
        {
            await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            lines.Update(line);
        }

        return line;
    }
}

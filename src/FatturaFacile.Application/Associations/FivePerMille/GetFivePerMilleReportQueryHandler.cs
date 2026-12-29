// <copyright file="GetFivePerMilleReportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.FivePerMille;

/// <summary>Handles <see cref="GetFivePerMilleReportQuery"/>.</summary>
/// <param name="gate">The gate.</param>
/// <param name="allocations">The allocations.</param>
/// <param name="expenses">The expenses.</param>
/// <param name="categories">The categories.</param>
public sealed class GetFivePerMilleReportQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationFivePerMilleAllocation> allocations,
    IRepository<AssociationFivePerMilleExpense> expenses,
    IRepository<AssociationExpenseCategory> categories)
    : IRequestHandler<GetFivePerMilleReportQuery, FivePerMilleReportDto>
{
    /// <inheritdoc/>
    public Task<FivePerMilleReportDto> Handle(GetFivePerMilleReportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FivePerMilleReportDto> HandleCoreAsync(GetFivePerMilleReportQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireReadAsync(cancellationToken).ConfigureAwait(false);
        var allocation = await allocations.GetByIdAsync(request.AllocationId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Allocation not found.");
        var rows = await expenses.ListAsync(e => e.AllocationId == allocation.Id, cancellationToken).ConfigureAwait(false);
        var ids = rows.Select(e => e.CategoryId).Distinct().ToList();
        var byId = (await categories.ListAsync(c => ids.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);

        IReadOnlyList<FivePerMilleReportCategoryDto> used =
        [
            .. rows.GroupBy(e => e.CategoryId)
                .Select(g => new FivePerMilleReportCategoryDto(
                    byId.GetValueOrDefault(g.Key)?.Code ?? string.Empty,
                    byId.GetValueOrDefault(g.Key)?.Name ?? string.Empty,
                    g.Sum(e => e.Amount)))
                .OrderBy(c => c.Code, StringComparer.Ordinal),
        ];
        var spent = used.Sum(c => c.Amount);

        return new FivePerMilleReportDto(
            new FivePerMilleReportHeaderDto(allocation.Id, allocation.ReferenceYear, allocation.ReceivedOn, allocation.Amount),
            used,
            spent,
            allocation.Amount - spent);
    }
}

// <copyright file="GetFivePerMilleCsvQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Common.Export;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.FivePerMille;

/// <summary>Handles <see cref="GetFivePerMilleCsvQuery"/>.</summary>
/// <param name="gate">The gate.</param>
/// <param name="allocations">The allocations.</param>
/// <param name="expenses">The expenses.</param>
/// <param name="categories">The categories.</param>
public sealed class GetFivePerMilleCsvQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationFivePerMilleAllocation> allocations,
    IRepository<AssociationFivePerMilleExpense> expenses,
    IRepository<AssociationExpenseCategory> categories)
    : IRequestHandler<GetFivePerMilleCsvQuery, AssociationFileDto>
{
    /// <inheritdoc/>
    public Task<AssociationFileDto> Handle(GetFivePerMilleCsvQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AssociationFileDto> HandleCoreAsync(GetFivePerMilleCsvQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireReadAsync(cancellationToken).ConfigureAwait(false);
        var allocation = await allocations.GetByIdAsync(request.AllocationId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Allocation not found.");
        var rows = await expenses.ListAsync(e => e.AllocationId == allocation.Id, cancellationToken).ConfigureAwait(false);
        var ids = rows.Select(e => e.CategoryId).Distinct().ToList();
        var byId = (await categories.ListAsync(c => ids.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);

        var csv = new CsvBuilder();
        csv.Row("date", "category_code", "category", "description", "amount");
        foreach (var row in rows.OrderBy(e => e.IncurredOn))
        {
            var category = byId.GetValueOrDefault(row.CategoryId);
            csv.Row(
                row.IncurredOn.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture),
                LedgerAccountsExporter.Neutralize(category?.Code ?? string.Empty),
                LedgerAccountsExporter.Neutralize(category?.Name ?? string.Empty),
                LedgerAccountsExporter.Neutralize(row.Description),
                row.Amount);
        }

        byte[] content = [.. Encoding.UTF8.GetPreamble(), .. Encoding.UTF8.GetBytes(csv.ToString())];
        return new AssociationFileDto(content, "text/csv; charset=utf-8", "five-per-mille.csv");
    }
}

// <copyright file="ExportWipValuationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.IndustrialCosting.Common;
using FatturaFacile.Domain.IndustrialCosting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.IndustrialCosting.Wip;

/// <summary>Handles <see cref="ExportWipValuationCommand"/>.</summary>
/// <param name="valuations">The valuation lines.</param>
/// <param name="exporter">The exporter.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ExportWipValuationCommandHandler(
    IRepository<WipInventoryValuation> valuations, WipValuationExporter exporter, TimeProvider clock, IUnitOfWork unitOfWork)
    : IRequestHandler<ExportWipValuationCommand, WipExportFile>
{
    /// <inheritdoc/>
    public Task<WipExportFile> Handle(ExportWipValuationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WipExportFile> HandleCoreAsync(ExportWipValuationCommand request, CancellationToken cancellationToken)
    {
        var year = request.FiscalYear!.Value;
        var month = request.Month!.Value;
        var standard = request.Standard!;
        var rows = (await valuations
                .ListAsync(v => v.FiscalYear == year && v.PeriodMonth == month && v.AccountingStandard == standard, cancellationToken)
                .ConfigureAwait(false))
            .OrderBy(v => v.ItemType, StringComparer.Ordinal)
            .ThenBy(v => v.ProductLabel, StringComparer.Ordinal)
            .ToList();
        if (rows.Count == 0)
        {
            throw IndustrialCostingErrors.ValuationNotFound();
        }

        var file = await exporter.ExportAsync(rows, request, cancellationToken).ConfigureAwait(false);
        var now = clock.GetUtcNow().UtcDateTime;
        foreach (var row in rows)
        {
            row.ExportedAt = now;
            valuations.Update(row);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return file;
    }
}

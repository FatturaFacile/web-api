// <copyright file="SaveDriverMatrixCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.IndustrialCosting.Common;
using FatturaFacile.Domain.IndustrialCosting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.IndustrialCosting.Matrix;

/// <summary>Handles <see cref="SaveDriverMatrixCommand"/>.</summary>
/// <param name="cells">The cells.</param>
/// <param name="centers">The centers.</param>
/// <param name="drivers">The drivers.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SaveDriverMatrixCommandHandler(
    IRepository<DriverMatrixCell> cells,
    IRepository<IndustrialCostCenter> centers,
    IRepository<CostAllocationDriver> drivers,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<SaveDriverMatrixCommand, IReadOnlyList<DriverMatrixCellDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<DriverMatrixCellDto>> Handle(SaveDriverMatrixCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static DriverMatrixCell? Find(IEnumerable<DriverMatrixCell> rows, DriverMatrixCellInput input) =>
        rows.FirstOrDefault(c => c.SourceCostCenterId == input.SourceCostCenterId.Value
            && c.TargetCostCenterId == input.TargetCostCenterId.Value
            && c.DriverId == input.DriverId.Value);

    private async Task<IReadOnlyList<DriverMatrixCellDto>> HandleCoreAsync(SaveDriverMatrixCommand request, CancellationToken cancellationToken)
    {
        var year = request.PeriodYear.Value!.Value;
        var month = request.PeriodMonth.Value!.Value;
        await EnsureReferencesAsync(request.Cells, cancellationToken).ConfigureAwait(false);
        var rows = (await cells.ListAsync(c => c.PeriodYear == year && c.PeriodMonth == month, cancellationToken).ConfigureAwait(false)).ToList();
        foreach (var input in request.Cells)
        {
            var existing = Find(rows, input);
            var quantity = input.DriverQuantity.Value ?? 0m;
            var percentage = input.AllocationPercentage.Value;
            if (quantity <= 0m && percentage is null)
            {
                if (existing is not null)
                {
                    cells.Remove(existing);
                    _ = rows.Remove(existing);
                }

                continue;
            }

            var cell = existing ?? new DriverMatrixCell
            {
                PeriodYear = year,
                PeriodMonth = month,
                SourceCostCenterId = input.SourceCostCenterId.Value!.Value,
                TargetCostCenterId = input.TargetCostCenterId.Value!.Value,
                DriverId = input.DriverId.Value,
            };
            cell.DriverQuantity = quantity;
            cell.AllocationPercentage = percentage;
            cell.IsOverride = input.IsOverride.Value ?? true;
            if (existing is null)
            {
                await cells.AddAsync(cell, cancellationToken).ConfigureAwait(false);
                rows.Add(cell);
            }
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(c => c.Id).Select(mapper.Map<DriverMatrixCellDto>)];
    }

    private async Task EnsureReferencesAsync(IReadOnlyList<DriverMatrixCellInput> inputs, CancellationToken cancellationToken)
    {
        if (inputs.Any(c => c.SourceCostCenterId.Value == c.TargetCostCenterId.Value))
        {
            throw IndustrialCostingErrors.SelfAllocation();
        }

        var centerIds = inputs.SelectMany(c => new[] { c.SourceCostCenterId.Value!.Value, c.TargetCostCenterId.Value!.Value }).Distinct().ToList();
        if (await centers.CountAsync(c => centerIds.Contains(c.Id), cancellationToken).ConfigureAwait(false) != centerIds.Count)
        {
            throw IndustrialCostingErrors.CellCenterMissing();
        }

        var driverIds = inputs.Where(c => c.DriverId.Value is not null).Select(c => c.DriverId.Value!.Value).Distinct().ToList();
        if (await drivers.CountAsync(d => driverIds.Contains(d.Id), cancellationToken).ConfigureAwait(false) != driverIds.Count)
        {
            throw IndustrialCostingErrors.CellDriverMissing();
        }
    }
}

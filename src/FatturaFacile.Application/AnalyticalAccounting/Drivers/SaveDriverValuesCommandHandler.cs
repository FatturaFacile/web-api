// <copyright file="SaveDriverValuesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Domain.AnalyticalAccounting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AnalyticalAccounting.Drivers;

/// <summary>Handles <see cref="SaveDriverValuesCommand"/> (Laravel "DriverValueService::upsert").</summary>
/// <param name="drivers">The drivers.</param>
/// <param name="values">The driver values.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SaveDriverValuesCommandHandler(IRepository<AllocationDriver> drivers, IRepository<DriverValue> values, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<SaveDriverValuesCommand, IReadOnlyList<DriverValueDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<DriverValueDto>> Handle(SaveDriverValuesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<DriverValueDto>> HandleCoreAsync(SaveDriverValuesCommand request, CancellationToken cancellationToken)
    {
        var driver = await drivers.GetByIdAsync(request.DriverId, cancellationToken).ConfigureAwait(false) ?? throw AnalyticalErrors.DriverNotFound();
        var periodKey = request.PeriodKey.Value!;
        var rows = request.Values.Value!;
        var existing = await values.ListAsync(v => v.AllocationDriverId == driver.Id && v.PeriodKey == periodKey, cancellationToken).ConfigureAwait(false);
        var byCenter = existing.ToDictionary(v => v.AnalyticalCenterId);
        var saved = new List<DriverValue>();
        foreach (var row in rows)
        {
            var centerId = row.AnalyticalCenterId!.Value;
            var amount = AnalyticalMoney.Round4(row.Value!.Value);
            if (byCenter.TryGetValue(centerId, out var current))
            {
                current.Value = amount;
                values.Update(current);
                saved.Add(current);
                continue;
            }

            var created = new DriverValue { AllocationDriverId = driver.Id, AnalyticalCenterId = centerId, PeriodKey = periodKey, Value = amount };
            await values.AddAsync(created, cancellationToken).ConfigureAwait(false);
            byCenter[centerId] = created;
            saved.Add(created);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return [.. saved.Select(mapper.Map<DriverValueDto>)];
    }
}

// <copyright file="FiscalClosurePresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FiscalPrinters;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Builds the closure views.</summary>
/// <param name="closures">The closures.</param>
/// <param name="devices">The devices.</param>
/// <param name="mapper">The mapper.</param>
public sealed class FiscalClosurePresenter(IRepository<DailyCorrispettiviClosure> closures, IRepository<FiscalPrinterDevice> devices, IMapper mapper)
{
    /// <summary>One closure.</summary>
    /// <param name="id">The closure.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view.</returns>
    /// <exception cref="EntityNotFoundException">The closure does not exist.</exception>
    public async Task<FiscalClosureDto> ByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var closure = await closures.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(DailyCorrispettiviClosure), id);
        return (await PresentAsync([closure], cancellationToken).ConfigureAwait(false))[0];
    }

    /// <summary>Several closures.</summary>
    /// <param name="rows">The closures.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The views.</returns>
    public Task<IReadOnlyList<FiscalClosureDto>> PresentAsync(IReadOnlyList<DailyCorrispettiviClosure> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return PresentCoreAsync(rows, cancellationToken);
    }

    private async Task<IReadOnlyList<FiscalClosureDto>> PresentCoreAsync(IReadOnlyList<DailyCorrispettiviClosure> rows, CancellationToken cancellationToken)
    {
        var ids = rows.Select(r => r.FiscalDeviceId).Distinct().ToArray();
        var owners = (await devices.ListAsync(d => ids.Contains(d.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(d => d.Id);
        return
        [
            .. rows.Select(r => mapper.Map<FiscalClosureDto>(r) with
            {
                Device = owners.TryGetValue(r.FiscalDeviceId, out var device) ? new FiscalClosureDeviceDto(device.Id, device.Name) : null,
                TotalVatBreakdown = FiscalJson.Read<List<VatBreakdownRow>>(r.TotalVatBreakdownJson) ?? [],
            }),
        ];
    }
}

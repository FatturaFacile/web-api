// <copyright file="FiscalOpenDay.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FiscalPrinters;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>What is known about the open fiscal day of a device.</summary>
/// <param name="emissions">The documents.</param>
/// <param name="closures">The closures.</param>
public sealed class FiscalOpenDay(IRepository<FiscalReceiptEmission> emissions, IRepository<DailyCorrispettiviClosure> closures)
{
    /// <summary>The Z closure the next documents belong to.</summary>
    /// <param name="deviceId">The device.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number after the last closure.</returns>
    public async Task<int> ZNumberAsync(Guid deviceId, CancellationToken cancellationToken)
    {
        var closed = await closures.ListAsync(c => c.FiscalDeviceId == deviceId, cancellationToken).ConfigureAwait(false);
        return closed.Select(c => c.ZReportNumber).DefaultIfEmpty(0).Max() + 1;
    }

    /// <summary>The documents of the open day the device accepted.</summary>
    /// <param name="deviceId">The device.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The documents.</returns>
    public async Task<IReadOnlyList<FiscalReceiptEmission>> EmissionsAsync(Guid deviceId, CancellationToken cancellationToken)
    {
        var number = await ZNumberAsync(deviceId, cancellationToken).ConfigureAwait(false);
        return await emissions.ListAsync(
            e => e.FiscalDeviceId == deviceId && e.ZClosureNumber == number
                && (e.TransmissionStatus == FiscalTransmissionStatuses.Sent || e.TransmissionStatus == FiscalTransmissionStatuses.Simulated),
            cancellationToken).ConfigureAwait(false);
    }

    /// <summary>The next number within a closure.</summary>
    /// <param name="deviceId">The device.</param>
    /// <param name="zNumber">The closure.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number.</returns>
    public async Task<int> NextProgressiveAsync(Guid deviceId, int zNumber, CancellationToken cancellationToken)
    {
        var rows = await emissions.ListAsync(e => e.FiscalDeviceId == deviceId && e.ZClosureNumber == zNumber, cancellationToken).ConfigureAwait(false);
        return rows.Select(e => e.ReceiptProgressiveNumber ?? 0).DefaultIfEmpty(0).Max() + 1;
    }

    /// <summary>The past business days that still have receipts in the open day.</summary>
    /// <param name="device">The device.</param>
    /// <param name="utcNow">The current instant.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dates, oldest first.</returns>
    public Task<IReadOnlyList<DateOnly>> PendingClosureDatesAsync(FiscalPrinterDevice device, DateTime utcNow, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(device);
        return PendingCoreAsync(device, utcNow, cancellationToken);
    }

    private async Task<IReadOnlyList<DateOnly>> PendingCoreAsync(FiscalPrinterDevice device, DateTime utcNow, CancellationToken cancellationToken)
    {
        var today = FiscalBusinessDay.Of(utcNow, device.CountryCode);
        var open = await EmissionsAsync(device.Id, cancellationToken).ConfigureAwait(false);
        return
        [
            .. open.Where(e => e.EmittedAt is not null)
                .Select(e => FiscalBusinessDay.Of(e.EmittedAt!.Value, device.CountryCode))
                .Where(d => d < today)
                .Distinct()
                .Order(),
        ];
    }
}

// <copyright file="PackingLabelService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// Builds and stores the carrier label of a parcel (Laravel "PackingWorkbenchService::label" and "renderLabel").
/// </summary>
/// <param name="sessions">The packing sessions.</param>
/// <param name="parcels">The parcels.</param>
/// <param name="orders">The sales orders.</param>
/// <param name="waves">The waves.</param>
/// <param name="snapshots">The presenter of orders.</param>
/// <param name="texts">The captions.</param>
public sealed class PackingLabelService(
    IRepository<PackingSession> sessions,
    IRepository<ShipmentParcel> parcels,
    IRepository<SalesOrder> orders,
    IRepository<PickingWave> waves,
    PackingSnapshotBuilder snapshots,
    PackingPrintTextReader texts)
{
    /// <summary>The sender printed on a label.</summary>
    public const string Sender = "Fattura Facile";

    /// <summary>Renders the label of a closed parcel as a file.</summary>
    /// <param name="parcel">The parcel.</param>
    /// <param name="format">"zpl" or "pdf".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.BusinessRuleViolationException">When the parcel is not closed.</exception>
    public Task<PackingLabelFile> FileAsync(ShipmentParcel parcel, string format, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(parcel);
        ArgumentNullException.ThrowIfNull(format);
        return FileCoreAsync(parcel, format, cancellationToken);
    }

    /// <summary>Renders the label of a parcel and keeps it on the parcel in the format the parcel was closed with.</summary>
    /// <param name="parcel">The parcel.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the label is kept; the parcel is tracked, not saved.</returns>
    public Task StoreAsync(ShipmentParcel parcel, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(parcel);
        return StoreCoreAsync(parcel, cancellationToken);
    }

    private async Task<PackingLabelFile> FileCoreAsync(ShipmentParcel parcel, string format, CancellationToken cancellationToken)
    {
        var content = await RenderAsync(parcel, format, cancellationToken).ConfigureAwait(false);
        var name = parcel.SsccCode ?? parcel.Id.ToString();
        return string.Equals(format, "pdf", StringComparison.OrdinalIgnoreCase)
            ? new PackingLabelFile(name + ".pdf", "application/pdf", content)
            : new PackingLabelFile(name + ".zpl", "application/x-zpl; charset=UTF-8", content);
    }

    private async Task StoreCoreAsync(ShipmentParcel parcel, CancellationToken cancellationToken)
    {
        var format = parcel.CarrierLabelFormat ?? "ZPL";
        var content = await RenderAsync(parcel, format, cancellationToken).ConfigureAwait(false);
        parcel.StoreLabel(string.Equals(format, "PDF", StringComparison.Ordinal) ? Convert.ToBase64String(content) : Encoding.UTF8.GetString(content));
        parcels.Update(parcel);
    }

    private async Task<byte[]> RenderAsync(ShipmentParcel parcel, string format, CancellationToken cancellationToken)
    {
        if (parcel.SsccCode is null)
        {
            throw WmsErrors.PackingParcelNotClosed();
        }

        var data = await DataAsync(parcel, cancellationToken).ConfigureAwait(false);
        var captions = await texts.ReadAsync(cancellationToken).ConfigureAwait(false);
        return string.Equals(format, "pdf", StringComparison.OrdinalIgnoreCase)
            ? ParcelLabelRenderer.Pdf(data, captions)
            : Encoding.UTF8.GetBytes(ParcelLabelRenderer.Zpl(data, captions));
    }

    private async Task<ParcelLabelData> DataAsync(ShipmentParcel parcel, CancellationToken cancellationToken)
    {
        var session = await sessions.GetByIdAsync(parcel.PackingSessionId, cancellationToken).ConfigureAwait(false) ?? throw WmsErrors.PackingSessionNotFound();
        var order = await orders.GetByIdAsync(parcel.SalesOrderId, cancellationToken).ConfigureAwait(false) ?? throw WmsErrors.PackingSessionWithoutOrder();
        var wave = session.PickingWaveId is { } waveId ? await waves.GetByIdAsync(waveId, cancellationToken).ConfigureAwait(false) : null;
        var sessionId = session.Id;
        return new ParcelLabelData(
            Sender,
            await snapshots.CustomerAsync(order, cancellationToken).ConfigureAwait(false),
            PackingWorkbenchRules.AddressLines(order.ShippingAddress),
            order.OrderNumber,
            wave?.WaveNumber,
            parcel.ParcelNumber,
            await parcels.CountAsync(p => p.PackingSessionId == sessionId, cancellationToken).ConfigureAwait(false),
            parcel.ActualWeightKg ?? parcel.TheoreticalWeightKg,
            parcel.SsccCode!,
            parcel.TrackingNumber);
    }
}

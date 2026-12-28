// <copyright file="FiscalReceiptPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.FiscalPrinters;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Builds the representation of fiscal documents.</summary>
/// <param name="devices">The devices.</param>
/// <param name="emissions">The documents.</param>
/// <param name="mapper">The mapper.</param>
public sealed class FiscalReceiptPresenter(IRepository<FiscalPrinterDevice> devices, IRepository<FiscalReceiptEmission> emissions, IMapper mapper)
{
    /// <summary>Presents one document with its lines and raw exchange.</summary>
    /// <param name="emission">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The representation.</returns>
    public async Task<FiscalReceiptDto> DetailAsync(FiscalReceiptEmission emission, CancellationToken cancellationToken) =>
        (await PresentAsync([emission], detail: true, cancellationToken).ConfigureAwait(false))[0];

    /// <summary>Presents documents.</summary>
    /// <param name="rows">The documents.</param>
    /// <param name="detail">Whether lines and raw exchange are included.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The representations.</returns>
    public Task<IReadOnlyList<FiscalReceiptDto>> PresentAsync(IReadOnlyList<FiscalReceiptEmission> rows, bool detail, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return PresentCoreAsync(rows, detail, cancellationToken);
    }

    private async Task<IReadOnlyList<FiscalReceiptDto>> PresentCoreAsync(IReadOnlyList<FiscalReceiptEmission> rows, bool detail, CancellationToken cancellationToken)
    {
        var deviceIds = rows.Select(r => r.FiscalDeviceId).Distinct().ToArray();
        var owners = (await devices.ListAsync(d => deviceIds.Contains(d.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(d => d.Id);
        var ids = rows.Select(r => (Guid?)r.Id).ToArray();
        var voids = await emissions.ListAsync(
            e => ids.Contains(e.OriginalEmissionId) && e.DocumentType == FiscalDocumentTypes.VoidReceipt && e.TransmissionStatus != FiscalTransmissionStatuses.Failed,
            cancellationToken).ConfigureAwait(false);
        var voided = voids.Select(v => v.OriginalEmissionId).ToHashSet();
        return [.. rows.Select(r => Present(r, owners.GetValueOrDefault(r.FiscalDeviceId), voided.Contains(r.Id), detail))];
    }

    private FiscalReceiptDto Present(FiscalReceiptEmission emission, FiscalPrinterDevice? device, bool voided, bool detail)
    {
        var pending = string.Equals(emission.TransmissionStatus, FiscalTransmissionStatuses.Pending, StringComparison.Ordinal);
        return mapper.Map<FiscalReceiptDto>(emission) with
        {
            Device = device is null ? null : new FiscalReceiptDeviceDto(device.Id, device.Name, device.CountryCode, device.DriverProtocol),
            VatBreakdown = FiscalJson.Read<List<VatBreakdownRow>>(emission.VatBreakdownJson) ?? [],
            Voided = voided && string.Equals(emission.DocumentType, FiscalDocumentTypes.SaleReceipt, StringComparison.Ordinal),
            Lines = detail ? FiscalJson.Read<List<ReceiptLine>>(emission.LinesJson) ?? [] : null,
            RawRequestPayload = detail || pending ? emission.RawRequestPayload : null,
            RawDeviceResponse = detail ? emission.RawDeviceResponse : null,
        };
    }
}

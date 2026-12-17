// <copyright file="CmmsTelemetryIngester.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Cmms.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Cmms;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Cmms.Meters;

/// <summary>Finds the asset of a telemetry message by identifier, code or barcode and records the reading.</summary>
/// <param name="assets">The managed assets.</param>
/// <param name="recorder">The meter recorder.</param>
public sealed class CmmsTelemetryIngester(IRepository<ManagedAsset> assets, CmmsMeterRecorder recorder)
{
    /// <summary>Records one message.</summary>
    /// <param name="message">The message, already validated.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The stored reading.</returns>
    public Task<AssetMeterReading> IngestAsync(TelemetryMessage message, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(message);
        return IngestCoreAsync(message with { Source = message.Source ?? CmmsVocabulary.IotSource }, cancellationToken);
    }

    private async Task<AssetMeterReading> IngestCoreAsync(TelemetryMessage message, CancellationToken cancellationToken)
    {
        IReadOnlyList<ManagedAsset> found;
        if (message.AssetId is { } id)
        {
            found = await assets.ListAsync(x => x.Id == id, cancellationToken).ConfigureAwait(false);
        }
        else if (!string.IsNullOrEmpty(message.AssetCode))
        {
            var code = message.AssetCode;
            found = await assets.ListAsync(x => x.AssetNumber == code, cancellationToken).ConfigureAwait(false);
        }
        else if (!string.IsNullOrEmpty(message.Barcode))
        {
            var barcode = message.Barcode;
            found = await assets.ListAsync(x => x.BarcodeTag == barcode, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            throw CmmsErrors.IdentifierRequired();
        }

        return found.Count > 0
            ? await recorder.RecordAsync(found[0].Id, message, cancellationToken).ConfigureAwait(false)
            : throw CmmsErrors.AssetNotFound();
    }
}

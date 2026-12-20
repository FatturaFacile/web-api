// <copyright file="ArubaNotificationRecorder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Keeps the notifications of the SDI about an invoice, and moves the state of an issued invoice along with them.</summary>
/// <param name="notifications">The notifications.</param>
/// <param name="clock">The clock.</param>
public sealed class ArubaNotificationRecorder(IRepository<ArubaNotification> notifications, IDateTimeProvider clock)
{
    /// <summary>Stores the notifications that are not stored yet; the caller saves.</summary>
    /// <param name="transmission">The invoice.</param>
    /// <param name="files">The notifications as Aruba keeps them.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of notifications that were new.</returns>
    public Task<int> RecordAsync(ArubaTransmission transmission, IReadOnlyList<ArubaNotificationFile> files, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(transmission);
        ArgumentNullException.ThrowIfNull(files);
        return RecordCoreAsync(transmission, files, cancellationToken);
    }

    private static void Follow(ArubaTransmission transmission, ArubaNotificationFile file)
    {
        if (string.IsNullOrEmpty(transmission.SdiId) && !string.IsNullOrEmpty(file.SdiId))
        {
            transmission.SdiId = file.SdiId;
        }

        if (string.Equals(transmission.Direction, ArubaDirections.Out, StringComparison.Ordinal)
            && ArubaNotificationTypes.StatusFor(file.NotifyType, file.OutcomeCode) is { } status)
        {
            transmission.Status = status;
        }
    }

    private async Task<int> RecordCoreAsync(ArubaTransmission transmission, IReadOnlyList<ArubaNotificationFile> files, CancellationToken cancellationToken)
    {
        var transmissionId = transmission.Id;
        var stored = await notifications.ListAsync(n => n.ArubaTransmissionId == transmissionId, cancellationToken).ConfigureAwait(false);
        var known = stored.Select(n => n.Filename).ToHashSet(StringComparer.Ordinal);
        var added = 0;
        foreach (var file in files.OrderBy(f => f.NotifiedAt).ThenBy(f => f.Filename, StringComparer.Ordinal))
        {
            if (!known.Add(file.Filename))
            {
                continue;
            }

            await notifications.AddAsync(
                new ArubaNotification
                {
                    ArubaTransmissionId = transmissionId,
                    Direction = transmission.Direction,
                    NotifyType = file.NotifyType,
                    Filename = file.Filename,
                    InvoiceFilename = file.InvoiceFilename,
                    SdiId = file.SdiId,
                    Result = file.Result,
                    OutcomeCode = file.OutcomeCode,
                    NotifiedAt = file.NotifiedAt,
                    XmlContent = file.Xml,
                },
                cancellationToken).ConfigureAwait(false);
            added++;
            Follow(transmission, file);
        }

        transmission.LastSyncedAt = clock.UtcNow;
        return added;
    }
}

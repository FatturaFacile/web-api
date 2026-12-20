// <copyright file="ArubaDownloadPoller.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ArubaEInvoicing;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Reads the job of a download request at Aruba and stores the archive once it is ready.</summary>
/// <param name="gateway">The Aruba gateway.</param>
/// <param name="storage">The file storage.</param>
/// <param name="clock">The clock.</param>
public sealed class ArubaDownloadPoller(IArubaGateway gateway, ArubaFileStorage storage, IDateTimeProvider clock)
{
    /// <summary>Updates a download request that is still waiting; the caller saves.</summary>
    /// <param name="download">The download request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the request is updated.</returns>
    public Task PollAsync(ArubaDownload download, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(download);
        return PollCoreAsync(download, cancellationToken);
    }

    private async Task PollCoreAsync(ArubaDownload download, CancellationToken cancellationToken)
    {
        if (!string.Equals(download.Status, ArubaDownloadStatuses.Requested, StringComparison.Ordinal))
        {
            return;
        }

        if (string.IsNullOrEmpty(download.JobId))
        {
            Fail(download, "The request has no job at Aruba.");
            return;
        }

        var poll = await gateway.PollDownloadAsync(download.JobId, cancellationToken).ConfigureAwait(false);
        if (string.Equals(poll.Status, ArubaDownloadStatuses.Ready, StringComparison.Ordinal) && poll.Content is { } content)
        {
            download.StoragePath = await storage.SaveAsync("downloads", $"{download.Id:N}.zip", content, cancellationToken).ConfigureAwait(false);
            download.Status = ArubaDownloadStatuses.Ready;
            download.CompletedAt = clock.UtcNow;
        }
        else if (!string.Equals(poll.Status, ArubaDownloadStatuses.Requested, StringComparison.Ordinal))
        {
            Fail(download, poll.Error ?? "Aruba could not prepare the archive.");
        }
    }

    private void Fail(ArubaDownload download, string error)
    {
        download.Status = ArubaDownloadStatuses.Failed;
        download.Error = error;
        download.CompletedAt = clock.UtcNow;
    }
}

// <copyright file="RfqNoticeSender.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.Logging;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Hands the notices of an RFQ operation to the transport after the operation is stored: a supplier without an address is
/// skipped and a transport failure is logged, never raised (the Laravel mails are queued after the commit).
/// </summary>
/// <param name="notifier">The transport.</param>
/// <param name="logger">The logger.</param>
public sealed class RfqNoticeSender(IRfqNotifier notifier, ILogger<RfqNoticeSender> logger)
{
    /// <summary>
    /// Sends the notices.
    /// </summary>
    /// <param name="notices">The notices.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when every notice was handed over.</returns>
    public Task SendAsync(IReadOnlyList<RfqNotice> notices, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(notices);
        return SendCoreAsync(notices, cancellationToken);
    }

    private async Task SendCoreAsync(IReadOnlyList<RfqNotice> notices, CancellationToken cancellationToken)
    {
        foreach (var notice in notices)
        {
            if (string.IsNullOrWhiteSpace(notice.Email))
            {
                RfqLog.NoticeSkipped(logger, notice.Kind, notice.RfqId, notice.SupplierId);
                continue;
            }

            try
            {
                await notifier.NotifyAsync(notice, cancellationToken).ConfigureAwait(false);
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                RfqLog.NoticeFailed(logger, exception, notice.Kind, notice.RfqId, notice.SupplierId);
            }
        }
    }
}

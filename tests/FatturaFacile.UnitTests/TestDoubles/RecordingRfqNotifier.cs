// <copyright file="RecordingRfqNotifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Rfqs;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// An RFQ notifier that records the notices (and can be told to fail).
/// </summary>
public sealed class RecordingRfqNotifier : IRfqNotifier
{
    public IList<RfqNotice> Notices { get; } = [];

    public bool Fail { get; set; }

    public Task NotifyAsync(RfqNotice notice, CancellationToken cancellationToken)
    {
        if (Fail)
        {
            throw new InvalidOperationException("The mail transport is down.");
        }

        Notices.Add(notice);
        return Task.CompletedTask;
    }
}

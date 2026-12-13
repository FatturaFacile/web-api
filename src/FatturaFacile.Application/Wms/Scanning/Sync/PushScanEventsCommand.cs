// <copyright file="PushScanEventsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.Scanning.Sync;

/// <summary>
/// Applies the offline queue of a terminal.
/// </summary>
public sealed record PushScanEventsCommand : ICommand<ScanPushSummaryDto>
{
    /// <summary>The most events of one push.</summary>
    public const int MaxEvents = 500;

    /// <summary>Gets the events.</summary>
    public IReadOnlyList<ScanEventInput>? Events { get; init; }
}

// <copyright file="FiscalDeviceStatusDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>The status of a device.</summary>
public sealed record FiscalDeviceStatusDto
{
    /// <summary>Gets the device.</summary>
    public Guid DeviceId { get; init; }

    /// <summary>Gets the state.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the firmware.</summary>
    public string? FirmwareVersion { get; init; }

    /// <summary>Gets the used fiscal memory.</summary>
    public int FiscalMemoryUsedPercent { get; init; }

    /// <summary>Gets a value indicating whether a closure is due.</summary>
    public bool ZClosureRequired { get; init; }

    /// <summary>Gets a value indicating whether there is paper.</summary>
    public bool PaperOk { get; init; }

    /// <summary>Gets the past days still open.</summary>
    public IReadOnlyList<DateOnly> PendingZClosureDates { get; init; } = [];

    /// <summary>Gets when it was checked.</summary>
    public DateTime CheckedAt { get; init; }

    /// <summary>Gets "simulated", "network" or "bridge".</summary>
    public string Transport { get; init; } = string.Empty;
}

// <copyright file="FiscalDeviceStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.FiscalPrinters;

/// <summary>The states of a fiscal device.</summary>
public static class FiscalDeviceStatuses
{
    /// <summary>Ready.</summary>
    public const string Online = "Online";

    /// <summary>Not answering.</summary>
    public const string Offline = "Offline";

    /// <summary>Out of paper.</summary>
    public const string PaperOut = "PaperOut";

    /// <summary>The fiscal memory is nearly full.</summary>
    public const string FiscalMemoryNearFull = "FiscalMemoryNearFull";

    /// <summary>A day is still to be closed.</summary>
    public const string ZClosureRequired = "ZClosureRequired";

    /// <summary>The device reported an error.</summary>
    public const string Error = "Error";

    /// <summary>Gets every state.</summary>
    public static IReadOnlyList<string> All { get; } = [Online, Offline, PaperOut, FiscalMemoryNearFull, ZClosureRequired, Error];
}

// <copyright file="WmsScanSignals.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// The feedback signals of a scan.
/// </summary>
public static class WmsScanSignals
{
    /// <summary>The scan was accepted.</summary>
    public const string Success = "success";

    /// <summary>The scan was accepted with a remark.</summary>
    public const string Warning = "warning";

    /// <summary>The scan was refused.</summary>
    public const string Error = "error";

    /// <summary>Gets every signal.</summary>
    public static IReadOnlyList<string> All { get; } = [Success, Warning, Error];
}

// <copyright file="MesIntegrationOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingMes;

/// <summary>The MES Core integration ("Manufacturing:Mes").</summary>
public sealed class MesIntegrationOptions
{
    /// <summary>The configuration section.</summary>
    public const string SectionName = "Manufacturing:Mes";

    /// <summary>Gets the signing keys by key id; two can be valid at once to rotate them.</summary>
    public IDictionary<string, MesKeyOptions> Keys { get; } = new Dictionary<string, MesKeyOptions>(StringComparer.Ordinal);

    /// <summary>Gets the breaks of the plant, excluded from the planned time of the shifts.</summary>
    public IList<MesShiftBreak> Breaks { get; } = [];

    /// <summary>Gets or sets the accepted clock difference of the signature, in seconds.</summary>
    public int SignatureToleranceSeconds { get; set; } = 300;

    /// <summary>Gets or sets the time zone of the plant.</summary>
    public string ShiftTimeZone { get; set; } = "Europe/Rome";

    /// <summary>Gets or sets the local start of the shift.</summary>
    public TimeOnly ShiftStartTime { get; set; } = new(6, 0);

    /// <summary>Gets or sets how many days of shifts are published.</summary>
    public int ShiftHorizonDays { get; set; } = 14;

    /// <summary>Gets or sets the default page size of the pull.</summary>
    public int DefaultPageSize { get; set; } = 500;

    /// <summary>Gets or sets the largest page of the pull.</summary>
    public int MaxPageSize { get; set; } = 1000;

    /// <summary>Gets or sets the largest page of the manifest.</summary>
    public int ManifestPageSize { get; set; } = 5000;
}

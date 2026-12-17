// <copyright file="MesTimesDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ShopFloor.Mes;

/// <summary>The times of a phase.</summary>
public sealed record MesTimesDto
{
    /// <summary>Gets the setup seconds.</summary>
    public long SetupSeconds { get; init; }

    /// <summary>Gets the run seconds.</summary>
    public long RunSeconds { get; init; }

    /// <summary>Gets the attended run seconds.</summary>
    public long AttendedRunSeconds { get; init; }

    /// <summary>Gets the unattended run seconds.</summary>
    public long UnattendedRunSeconds { get; init; }

    /// <summary>Gets the downtime seconds.</summary>
    public long DowntimeSeconds { get; init; }

    /// <summary>Gets the operator seconds.</summary>
    public long ManSeconds { get; init; }

    /// <summary>Gets the machine seconds.</summary>
    public long MachineSeconds { get; init; }

    /// <summary>Gets the setup minutes.</summary>
    public string SetupMinutes { get; init; } = "0.00";

    /// <summary>Gets the run minutes.</summary>
    public string RunMinutes { get; init; } = "0.00";

    /// <summary>Gets the downtime minutes.</summary>
    public string DowntimeMinutes { get; init; } = "0.00";

    /// <summary>Gets the operator minutes.</summary>
    public string ManMinutes { get; init; } = "0.00";

    /// <summary>Gets the machine minutes.</summary>
    public string MachineMinutes { get; init; } = "0.00";

    /// <summary>Gets the operator seconds by operator.</summary>
    public IReadOnlyDictionary<string, long> ManSecondsByOperator { get; init; } = new Dictionary<string, long>(StringComparer.Ordinal);

    /// <summary>Gets the downtime seconds by reason.</summary>
    public IReadOnlyDictionary<string, long> DowntimeSecondsByReason { get; init; } = new Dictionary<string, long>(StringComparer.Ordinal);
}

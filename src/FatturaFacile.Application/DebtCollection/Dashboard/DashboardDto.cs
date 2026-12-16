// <copyright file="DashboardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.DebtCollection.Dashboard;

/// <summary>The figures of the dunning dashboard.</summary>
public sealed record DashboardDto
{
    /// <summary>Gets the overdue positions per currency and jurisdiction.</summary>
    public IReadOnlyList<DashboardOverdueDto> Overdue { get; init; } = [];

    /// <summary>Gets what the proposal would send now.</summary>
    public DashboardProposalsDto Proposals { get; init; } = new(0, new Dictionary<string, int>(StringComparer.Ordinal));

    /// <summary>Gets the number of items the proposal leaves out.</summary>
    public int Excluded { get; init; }

    /// <summary>Gets the notices of the last 30 days.</summary>
    [JsonPropertyName("notices_30d")]
    public DashboardNoticesDto Notices30d { get; init; } = new(0, 0, 0);

    /// <summary>Gets the number of enforcement dossiers not yet closed.</summary>
    public int EnforcementOpen { get; init; }

    /// <summary>Gets the number of PEC notices still waiting for their delivery receipt.</summary>
    public int PecAwaitingReceipts { get; init; }

    /// <summary>Gets the interest the proposal would charge now, per currency.</summary>
    public IReadOnlyList<DashboardAmountDto> InterestAccrued { get; init; } = [];

    /// <summary>Gets the number of batches that are still running.</summary>
    public int BatchesRunning { get; init; }
}

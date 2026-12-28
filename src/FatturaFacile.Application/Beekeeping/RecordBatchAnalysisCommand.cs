// <copyright file="RecordBatchAnalysisCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Records the maturation and laboratory analysis of a batch; only the supplied fields change.
/// </summary>
public sealed record RecordBatchAnalysisCommand : ICommand<ExtractionBatchDto>
{
    /// <summary>Gets or initializes the batch.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets or initializes the maturation tank.</summary>
    public Optional<string?> TankCode { get; init; }

    /// <summary>Gets or initializes the decanting date.</summary>
    public Optional<DateOnly?> DecantedOn { get; init; }

    /// <summary>Gets or initializes the moisture in percent.</summary>
    public Optional<decimal?> MoisturePct { get; init; }

    /// <summary>Gets or initializes the HMF in mg/kg.</summary>
    public Optional<decimal?> HmfMgKg { get; init; }

    /// <summary>Gets or initializes the organoleptic notes.</summary>
    public Optional<string?> OrganolepticNotes { get; init; }
}

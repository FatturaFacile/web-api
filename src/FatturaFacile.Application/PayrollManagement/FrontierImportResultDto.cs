// <copyright file="FrontierImportResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The outcome of the import of the clock-in records into the work location ledger.</summary>
public sealed record FrontierImportResultDto
{
    /// <summary>Gets the days added.</summary>
    public int Created { get; init; }

    /// <summary>Gets the days recorded by an earlier import that changed.</summary>
    public int Updated { get; init; }

    /// <summary>Gets the days typed in by a user, which an import never overwrites.</summary>
    public int Skipped { get; init; }

    /// <summary>Gets the ledger of the year after the import.</summary>
    public FrontierTeleworkLogsDto Ledger { get; init; } = new();
}

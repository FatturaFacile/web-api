// <copyright file="UpdateClmContractCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Clm.Contracts;

/// <summary>
/// Changes the sent fields of a contract and snapshots a new version; sent clauses replace the stored ones.
/// </summary>
/// <param name="Id">The contract.</param>
public sealed record UpdateClmContractCommand(Guid Id) : ClmContractFields, ICommand<ClmContractDto>, ITransactionalRequest
{
    /// <summary>Gets the lifecycle state.</summary>
    public Optional<string?> Status { get; init; }

    /// <summary>Gets what changed, for the version snapshot.</summary>
    public Optional<string?> ChangeSummary { get; init; }

    /// <summary>Gets the clauses that replace the stored ones.</summary>
    public Optional<IReadOnlyList<ClmClauseInput>?> Clauses { get; init; }
}

// <copyright file="DraftClmContractCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Clm.Contracts;

/// <summary>
/// Drafts a contract from clause templates and custom clauses, with its first version snapshot.
/// </summary>
public sealed record DraftClmContractCommand : ClmContractFields, ICommand<ClmContractDto>, ITransactionalRequest
{
    /// <summary>Gets the contract number; generated ("CTR-2026-0001") when absent.</summary>
    public Optional<string?> ContractNumber { get; init; }

    /// <summary>Gets the templates whose clauses are cloned into the contract, as UUID strings.</summary>
    public Optional<IReadOnlyList<string>?> ClauseTemplateIds { get; init; }

    /// <summary>Gets the clauses written for the contract.</summary>
    public Optional<IReadOnlyList<ClmClauseInput>?> CustomClauses { get; init; }

    /// <summary>Gets the free metadata as a JSON object.</summary>
    public Optional<string?> Metadata { get; init; }
}

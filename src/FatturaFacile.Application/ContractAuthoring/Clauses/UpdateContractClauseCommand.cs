// <copyright file="UpdateContractClauseCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ContractAuthoring.Clauses;

/// <summary>
/// Changes the descriptive fields of a clause that are sent: the code, the title and the category. The wording changes through
/// new versions.
/// </summary>
/// <param name="Id">The clause.</param>
public sealed record UpdateContractClauseCommand(Guid Id) : ICommand<ContractClauseDto>, ITransactionalRequest
{
    /// <summary>Gets the code.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the title.</summary>
    public Optional<string?> Title { get; init; }

    /// <summary>Gets the category; a category sent as null clears it.</summary>
    public Optional<string?> Category { get; init; }
}

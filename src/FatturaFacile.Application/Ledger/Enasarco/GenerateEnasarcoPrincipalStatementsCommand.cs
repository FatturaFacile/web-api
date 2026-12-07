// <copyright file="GenerateEnasarcoPrincipalStatementsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Enasarco;

/// <summary>
/// Generates the ENASARCO statements of the principal for a quarter (Laravel "EnasarcoController@generatePrincipalStatement").
/// </summary>
public sealed record GenerateEnasarcoPrincipalStatementsCommand : ICommand<IReadOnlyList<EnasarcoPrincipalStatementDto>>, ITransactionalRequest
{
    /// <summary>
    /// Gets the year.
    /// </summary>
    public int? Year { get; init; }

    /// <summary>
    /// Gets the quarter (1 to 4).
    /// </summary>
    public int? Quarter { get; init; }

    /// <summary>
    /// Gets the agent type the statements are generated for.
    /// </summary>
    public string? AgentType { get; init; }

    /// <summary>
    /// Gets other agent types whose parameters must exist as well, if any.
    /// </summary>
    public IReadOnlyList<string>? AgentTypes { get; init; }
}

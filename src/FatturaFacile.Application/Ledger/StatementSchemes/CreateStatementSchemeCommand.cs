// <copyright file="CreateStatementSchemeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.StatementSchemes;

/// <summary>
/// Creates a statement scheme with its rows (Laravel "StatementSchemeController@store").
/// </summary>
public sealed record CreateStatementSchemeCommand : ICommand<StatementSchemeDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the name.
    /// </summary>
    public Optional<string?> Name { get; init; }

    /// <summary>
    /// Gets the statement type: "income_statement" or "balance_sheet".
    /// </summary>
    public Optional<string?> StatementType { get; init; }

    /// <summary>
    /// Gets the description.
    /// </summary>
    public Optional<string?> Description { get; init; }

    /// <summary>
    /// Gets the rows, in order.
    /// </summary>
    public Optional<IReadOnlyList<StatementSchemeRowInput>?> Rows { get; init; }
}

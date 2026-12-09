// <copyright file="PayStatementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AgentCommissions.Statements;

/// <summary>
/// Settles an approved or invoiced statement.
/// </summary>
public sealed record PayStatementCommand : ICommand<StatementDto>, ITransactionalRequest
{
    /// <summary>Longest payment reference.</summary>
    public const int ReferenceMaxLength = 120;

    /// <summary>Gets the statement.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the payment reference.</summary>
    public Optional<string?> Reference { get; init; }

    /// <summary>Gets the day of the payment; now when it is missing.</summary>
    public Optional<DateOnly?> PaidOn { get; init; }
}

// <copyright file="PrepareSelfBillingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AgentCommissions.Statements;

/// <summary>
/// Prepares the commission invoice of the agent (parcella) or the self-billing document (autofattura provvigionale) of an approved
/// statement: the figures and the numbering, ready for the invoicing flow.
/// </summary>
public sealed record PrepareSelfBillingCommand : ICommand<StatementDto>, ITransactionalRequest
{
    /// <summary>Gets the statement.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the date of the document; today when it is missing.</summary>
    public Optional<DateOnly?> Date { get; init; }
}

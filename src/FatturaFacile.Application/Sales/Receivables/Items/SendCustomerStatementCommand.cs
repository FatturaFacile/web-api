// <copyright file="SendCustomerStatementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// Queues the delivery of a customer statement by mail.
/// </summary>
/// <param name="CustomerId">The customer.</param>
public sealed record SendCustomerStatementCommand(Guid CustomerId) : ICommand<StatementDispatchDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the first day of the statement.
    /// </summary>
    public Optional<DateOnly?> From { get; init; }

    /// <summary>
    /// Gets the last day of the statement.
    /// </summary>
    public Optional<DateOnly?> To { get; init; }

    /// <summary>
    /// Gets the recipient; the email of the customer when omitted.
    /// </summary>
    public Optional<string?> Recipient { get; init; }

    /// <summary>
    /// Gets the locale of the mail.
    /// </summary>
    public Optional<string?> Locale { get; init; }
}

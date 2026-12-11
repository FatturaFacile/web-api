// <copyright file="CreateRmaCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.Rmas;

/// <summary>
/// Requests the return of goods sold on an invoice or a sales order ("POST /api/v1/returns/rmas", Laravel "RmaService::create").
/// </summary>
public sealed record CreateRmaCommand : ICommand<RmaDto>, ITransactionalRequest
{
    /// <summary>Gets the customer.</summary>
    public Optional<Guid?> ContactId { get; init; }

    /// <summary>Gets the invoice the goods were sold with.</summary>
    public Optional<Guid?> InvoiceId { get; init; }

    /// <summary>Gets the sales order of the goods.</summary>
    public Optional<Guid?> SalesOrderId { get; init; }

    /// <summary>Gets the reason code.</summary>
    public Optional<string?> ReasonCode { get; init; }

    /// <summary>Gets the day of the request (default today).</summary>
    public Optional<DateOnly?> RequestedOn { get; init; }

    /// <summary>Gets a value indicating whether an approver accepts the return after its window.</summary>
    public Optional<bool?> OverrideWindow { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }

    /// <summary>Gets the lines.</summary>
    public Optional<IReadOnlyList<RmaLineInput>?> Lines { get; init; }
}

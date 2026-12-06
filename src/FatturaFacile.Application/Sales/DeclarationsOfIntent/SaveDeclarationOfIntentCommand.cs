// <copyright file="SaveDeclarationOfIntentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.DeclarationsOfIntent;

/// <summary>
/// Creates a declaration of intent (no <see cref="Id"/>) or rewrites one ("POST" and "PUT" on
/// "/api/v1/invoicing/declarations-of-intent"); both need the whole declaration.
/// </summary>
/// <param name="Id">The declaration to rewrite, or <see langword="null"/> to create one.</param>
public sealed record SaveDeclarationOfIntentCommand(Guid? Id = null) : ICommand<DeclarationOfIntentDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the customer or supplier (required, must exist).
    /// </summary>
    public Optional<Guid?> ContactId { get; init; }

    /// <summary>
    /// Gets the direction ("received" or "issued", "received" when omitted).
    /// </summary>
    public Optional<string?> Direction { get; init; }

    /// <summary>
    /// Gets the protocol number (required, 17 digits, "-" or "/" and 6 digits; unique per direction inside the tenant).
    /// </summary>
    public Optional<string?> ProtocolNumber { get; init; }

    /// <summary>
    /// Gets the receipt date (required).
    /// </summary>
    public Optional<DateOnly?> ReceiptDate { get; init; }

    /// <summary>
    /// Gets the year (required, 2000 to 2100).
    /// </summary>
    public Optional<int?> Year { get; init; }

    /// <summary>
    /// Gets the ceiling (required, greater than zero, two decimals).
    /// </summary>
    public Optional<decimal?> PlafondAmount { get; init; }

    /// <summary>
    /// Gets the first day of validity (required).
    /// </summary>
    public Optional<DateOnly?> ValidFrom { get; init; }

    /// <summary>
    /// Gets the last day of validity (required, not before the first one).
    /// </summary>
    public Optional<DateOnly?> ValidTo { get; init; }

    /// <summary>
    /// Gets the notes (at most 2000 characters).
    /// </summary>
    public Optional<string?> Notes { get; init; }
}

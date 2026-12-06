// <copyright file="CreateOpenItemCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Registers a manual supplier open item: a document that did not come as an electronic or Swiss QR invoice. It is not posted in
/// the ledger by this module.
/// </summary>
public sealed record CreateOpenItemCommand : ICommand<OpenItemDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the supplier (a contact of the tenant).
    /// </summary>
    public Optional<Guid?> SupplierId { get; init; }

    /// <summary>
    /// Gets the kind ("invoice" by default, or "credit_note").
    /// </summary>
    public Optional<string?> Kind { get; init; }

    /// <summary>
    /// Gets the number of the document.
    /// </summary>
    public Optional<string?> DocumentNumber { get; init; }

    /// <summary>
    /// Gets the document date.
    /// </summary>
    public Optional<string?> DocumentDate { get; init; }

    /// <summary>
    /// Gets the due date.
    /// </summary>
    public Optional<string?> DueDate { get; init; }

    /// <summary>
    /// Gets the ISO 4217 currency code.
    /// </summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>
    /// Gets the amount of the document.
    /// </summary>
    public Optional<decimal?> Amount { get; init; }

    /// <summary>
    /// Gets the IBAN to pay.
    /// </summary>
    public Optional<string?> CreditorIban { get; init; }

    /// <summary>
    /// Gets the cash discount percentage of the document.
    /// </summary>
    public Optional<decimal?> SkontoPercentage { get; init; }

    /// <summary>
    /// Gets the days within which the cash discount applies.
    /// </summary>
    public Optional<int?> SkontoDays { get; init; }

    /// <summary>
    /// Gets the notes.
    /// </summary>
    public Optional<string?> Notes { get; init; }
}

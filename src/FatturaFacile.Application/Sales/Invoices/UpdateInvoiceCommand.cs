// <copyright file="UpdateInvoiceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Updates the notes, the print language and the due date of an invoice ("PUT|PATCH /api/v1/sales/invoices/{id}", Laravel
/// "UpdateInvoiceRequest"): the lines and the amounts of an issued document are never rewritten. The due date of an issued
/// invoice is part of its payment schedule and cannot change.
/// </summary>
/// <param name="Id">The invoice identifier.</param>
public sealed record UpdateInvoiceCommand(Guid Id) : ICommand<InvoiceDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the notes.
    /// </summary>
    public Optional<string?> Notes { get; init; }

    /// <summary>
    /// Gets the print language.
    /// </summary>
    public Optional<string?> Locale { get; init; }

    /// <summary>
    /// Gets the due date.
    /// </summary>
    public Optional<DateOnly?> DueDate { get; init; }
}

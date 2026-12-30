// <copyright file="RunDeferredInvoicingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Runs the deferred billing: one deferred invoice per customer for every delivery note dispatched up to a date and not billed
/// yet (Laravel "OrderBillingController@deferredRun"). The run is not one transaction: each group commits on its own.
/// </summary>
public sealed record RunDeferredInvoicingCommand : ICommand<DeferredRunResultDto>
{
    /// <summary>
    /// Gets the last dispatch date to bill (required).
    /// </summary>
    public Optional<DateOnly?> UpToDate { get; init; }

    /// <summary>
    /// Gets the customer to restrict the run to.
    /// </summary>
    public Optional<Guid?> ContactId { get; init; }

    /// <summary>
    /// Gets the date of the invoices (not before the up-to date).
    /// </summary>
    public Optional<DateOnly?> Date { get; init; }

    /// <summary>
    /// Gets the due date of the invoices (not before the up-to date).
    /// </summary>
    public Optional<DateOnly?> DueDate { get; init; }
}

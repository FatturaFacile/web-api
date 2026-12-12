// <copyright file="InvoiceRepairOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Repairs;

/// <summary>
/// Invoices a repair outside warranty, once ("POST /api/v1/inventory/repair-orders/{id}/invoice"): a labour line for the labour amount and a
/// line for each spare part, through the ordinary sales invoice flow. No VAT rate is assumed: the request states it.
/// </summary>
/// <param name="Id">The repair order.</param>
public sealed record InvoiceRepairOrderCommand(Guid Id) : ICommand<RepairInvoiceResultDto>, ITransactionalRequest
{
    /// <summary>Gets the VAT rate of every line that does not state its own.</summary>
    public Optional<decimal?> TaxRate { get; init; }

    /// <summary>Gets the date of the invoice; today on the calendar of the company when not stated.</summary>
    public Optional<DateOnly?> Date { get; init; }

    /// <summary>Gets the currency of the invoice; the default currency of the tenant when not stated.</summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>Gets what the request states about the spare parts.</summary>
    public Optional<IReadOnlyList<RepairInvoicePartInput>?> Parts { get; init; }
}

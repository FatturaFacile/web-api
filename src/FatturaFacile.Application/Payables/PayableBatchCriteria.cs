// <copyright file="PayableBatchCriteria.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Payables;

/// <summary>
/// The criteria of a payment batch once validated and resolved: the items due by the cutoff date (or whose cash discount deadline
/// falls by it), narrowed down to the items and credit notes ticked in the wizard.
/// </summary>
/// <param name="Currency">The currency of the batch, in capitals.</param>
/// <param name="CutoffDate">The cutoff date.</param>
/// <param name="ExecutionDate">The date the batch is paid (today).</param>
/// <param name="IncludeSkonto">Whether the cash discount is taken when it is available.</param>
/// <param name="SupplierIds">The suppliers the batch is restricted to; <see langword="null"/> for every supplier.</param>
/// <param name="ItemIds">The invoices ticked; <see langword="null"/> when none were picked one by one.</param>
/// <param name="SetOffIds">The credit notes ticked; <see langword="null"/> to allow every credit note.</param>
/// <param name="NetCreditNotes">Whether the supplier credit notes are offset against the invoices.</param>
/// <param name="BankAccountId">The bank account the run is paid from, if chosen.</param>
/// <param name="Notes">The notes of the run, if any.</param>
public sealed record PayableBatchCriteria(
    string Currency,
    DateOnly CutoffDate,
    DateOnly ExecutionDate,
    bool IncludeSkonto,
    IReadOnlyList<Guid>? SupplierIds,
    IReadOnlyList<Guid>? ItemIds,
    IReadOnlyList<Guid>? SetOffIds,
    bool NetCreditNotes = true,
    Guid? BankAccountId = null,
    string? Notes = null);

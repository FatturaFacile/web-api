// <copyright file="PlannedTransfer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Payables;

/// <summary>
/// A bank transfer of a planned run: one per supplier, creditor IBAN and currency.
/// </summary>
/// <param name="SupplierId">The supplier.</param>
/// <param name="CreditorIban">The creditor IBAN.</param>
/// <param name="Currency">The currency.</param>
/// <param name="GrossAmount">The sum of the open amounts of the invoices.</param>
/// <param name="SkontoAmount">The cash discount taken.</param>
/// <param name="CreditNettedAmount">The credit notes offset.</param>
/// <param name="Amount">The cash to transfer.</param>
/// <param name="ItemIds">The invoices the transfer pays.</param>
/// <param name="DocumentNumbers">The numbers of those invoices.</param>
public sealed record PlannedTransfer(
    Guid SupplierId,
    string? CreditorIban,
    string Currency,
    decimal GrossAmount,
    decimal SkontoAmount,
    decimal CreditNettedAmount,
    decimal Amount,
    IReadOnlyList<Guid> ItemIds,
    IReadOnlyList<string> DocumentNumbers);

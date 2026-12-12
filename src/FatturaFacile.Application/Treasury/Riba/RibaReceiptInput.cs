// <copyright file="RibaReceiptInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.Riba;

/// <summary>
/// One receipt of a new Ri.Ba. batch, as it was sent (the validator answers like the Laravel form request).
/// </summary>
/// <param name="InvoiceId">The customer invoice to collect.</param>
/// <param name="DueDate">The due date of the receipt.</param>
/// <param name="Amount">The amount, the open balance of the invoice not yet in a receipt when left out.</param>
/// <param name="DebtorAbi">The ABI of the bank of the customer, read from the IBAN of the customer when left out.</param>
/// <param name="DebtorCab">The CAB of the bank of the customer, read from the IBAN of the customer when left out.</param>
public sealed record RibaReceiptInput(Guid? InvoiceId, DateOnly? DueDate, decimal? Amount, string? DebtorAbi, string? DebtorCab);

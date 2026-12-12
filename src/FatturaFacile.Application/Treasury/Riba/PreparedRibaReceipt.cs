// <copyright file="PreparedRibaReceipt.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Treasury.Riba;

/// <summary>
/// A receipt of a new Ri.Ba. batch with the customer data the CBI file needs, checked against the invoice.
/// </summary>
/// <param name="Invoice">The invoice to collect.</param>
/// <param name="ContactId">The customer.</param>
/// <param name="Iban">The IBAN of the customer, empty when unknown.</param>
/// <param name="DueDate">The due date.</param>
/// <param name="Amount">The amount.</param>
/// <param name="DebtorName">The name of the customer.</param>
/// <param name="DebtorTaxCode">The tax code of the customer.</param>
/// <param name="DebtorAddress">The street and number of the customer.</param>
/// <param name="DebtorPostalCode">The postal code of the customer.</param>
/// <param name="DebtorCity">The city and province of the customer.</param>
/// <param name="DebtorAbi">The ABI of the bank of the customer.</param>
/// <param name="DebtorCab">The CAB of the bank of the customer.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The columns of the record, as the Laravel table holds them.")]
public sealed record PreparedRibaReceipt(
    Invoice Invoice,
    Guid ContactId,
    string Iban,
    DateOnly DueDate,
    decimal Amount,
    string DebtorName,
    string DebtorTaxCode,
    string DebtorAddress,
    string DebtorPostalCode,
    string DebtorCity,
    string DebtorAbi,
    string DebtorCab);

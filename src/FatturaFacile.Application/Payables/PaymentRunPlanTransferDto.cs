// <copyright file="PaymentRunPlanTransferDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// A transfer of the plan of a payment run (Laravel "PaymentRunPlanner" transfer).
/// </summary>
/// <param name="SupplierId">The supplier.</param>
/// <param name="CreditorIban">The IBAN of the creditor.</param>
/// <param name="Currency">The currency.</param>
/// <param name="GrossAmount">The sum of the invoices.</param>
/// <param name="SkontoAmount">The cash discount taken.</param>
/// <param name="CreditNettedAmount">The credit notes offset.</param>
/// <param name="Amount">The cash to transfer.</param>
/// <param name="ItemsCount">The number of invoices.</param>
/// <param name="ItemIds">The open items of the transfer.</param>
/// <param name="DocumentNumbers">The numbers of the documents of the transfer.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A flat response contract that mirrors the Laravel resource field by field.")]

public sealed record PaymentRunPlanTransferDto(
    Guid SupplierId,
    string? CreditorIban,
    string Currency,
    string GrossAmount,
    string SkontoAmount,
    string CreditNettedAmount,
    string Amount,
    int ItemsCount,
    IReadOnlyList<Guid> ItemIds,
    IReadOnlyList<string> DocumentNumbers);

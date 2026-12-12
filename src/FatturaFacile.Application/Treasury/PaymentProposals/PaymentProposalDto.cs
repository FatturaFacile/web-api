// <copyright file="PaymentProposalDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.PaymentProposals;

/// <summary>
/// A payment proposal as the API shows it (Laravel "PaymentProposalResource").
/// </summary>
/// <param name="Id">The proposal.</param>
/// <param name="ProposalNumber">The number.</param>
/// <param name="Status">The status: draft, converted or rejected.</param>
/// <param name="BankAccountId">The bank account the payments leave.</param>
/// <param name="Format">The payment file format.</param>
/// <param name="ExecutionDate">The day the bank executes the payments.</param>
/// <param name="DueUntil">The last due date the proposal covers.</param>
/// <param name="IncludeDiscounts">Whether the invoices with an open early payment discount are proposed.</param>
/// <param name="Currency">The currency.</param>
/// <param name="TotalAmount">The amount to pay.</param>
/// <param name="TotalDiscount">The early payment discounts taken.</param>
/// <param name="ItemCount">The number of invoices.</param>
/// <param name="CreatedBy">The user who prepared the proposal.</param>
/// <param name="ApprovedBy">The user who approved the proposal.</param>
/// <param name="ApprovedAt">When the proposal was approved.</param>
/// <param name="RejectionReason">Why the proposal was rejected.</param>
/// <param name="PaymentBatchId">The payment batch the approval created.</param>
/// <param name="Lines">The invoices, or <see langword="null"/> in a list.</param>
public sealed record PaymentProposalDto(
    Guid Id,
    string ProposalNumber,
    string Status,
    Guid BankAccountId,
    string Format,
    DateOnly ExecutionDate,
    DateOnly DueUntil,
    bool IncludeDiscounts,
    string Currency,
    decimal TotalAmount,
    decimal TotalDiscount,
    int ItemCount,
    Guid? CreatedBy,
    Guid? ApprovedBy,
    DateTime? ApprovedAt,
    string? RejectionReason,
    Guid? PaymentBatchId,
    IReadOnlyList<PaymentProposalLineDto>? Lines);

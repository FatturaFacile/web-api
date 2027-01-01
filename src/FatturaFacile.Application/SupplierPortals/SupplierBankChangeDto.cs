// <copyright file="SupplierBankChangeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A bank detail change for the staff.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="SupplierName">The supplier name.</param>
/// <param name="Source">internal or portal.</param>
/// <param name="RequestedBy">The requester.</param>
/// <param name="AccountHolder">The account holder.</param>
/// <param name="Iban">The new IBAN.</param>
/// <param name="Bic">The BIC.</param>
/// <param name="BankName">The bank.</param>
/// <param name="PreviousIban">The IBAN on file.</param>
/// <param name="Reason">The reason.</param>
/// <param name="Status">The status.</param>
/// <param name="CallbackVerifiedAt">Callback time.</param>
/// <param name="CallbackVerifiedBy">Who called.</param>
/// <param name="CallbackNote">The note.</param>
/// <param name="ApprovalsRequired">Approvals needed.</param>
/// <param name="Approvals">The decisions.</param>
/// <param name="DecidedAt">Decision time.</param>
/// <param name="AppliedAt">Application time.</param>
/// <param name="RejectionReason">Why rejected.</param>
/// <param name="CreatedAt">Request time.</param>
public sealed record SupplierBankChangeDto(Guid Id, Guid SupplierId, string? SupplierName, string Source, Guid? RequestedBy, string AccountHolder, string Iban, string? Bic, string? BankName, string? PreviousIban, string? Reason, string Status, DateTime? CallbackVerifiedAt, Guid? CallbackVerifiedBy, string? CallbackNote, int ApprovalsRequired, IReadOnlyList<SupplierBankApprovalDto> Approvals, DateTime? DecidedAt, DateTime? AppliedAt, string? RejectionReason, DateTime? CreatedAt);

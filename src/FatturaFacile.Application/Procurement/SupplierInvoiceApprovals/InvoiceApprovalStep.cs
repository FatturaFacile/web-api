// <copyright file="InvoiceApprovalStep.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.SupplierInvoiceApprovals;

/// <summary>
/// A level of approval planned for an invoice.
/// </summary>
/// <param name="TierLevel">The level.</param>
/// <param name="ApproverType">"role" or "user".</param>
/// <param name="ApproverValue">The role or the user.</param>
public sealed record InvoiceApprovalStep(int TierLevel, string ApproverType, string ApproverValue);

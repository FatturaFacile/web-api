// <copyright file="SupplierInvoiceApprovalStepDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.SupplierInvoiceApprovals;

/// <summary>
/// A step of the approval of a supplier invoice.
/// </summary>
/// <param name="Id">The workflow step; <see langword="null"/> for a level not opened yet.</param>
/// <param name="TierLevel">The level of the matrix tier.</param>
/// <param name="AssignedRole">The role that has to approve.</param>
/// <param name="AssignedUserId">The user that has to approve.</param>
/// <param name="Status">The status of the step.</param>
public sealed record SupplierInvoiceApprovalStepDto(Guid? Id, int TierLevel, string? AssignedRole, string? AssignedUserId, string Status);

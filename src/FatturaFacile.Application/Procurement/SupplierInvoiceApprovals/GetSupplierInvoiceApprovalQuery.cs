// <copyright file="GetSupplierInvoiceApprovalQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.SupplierInvoiceApprovals;

/// <summary>
/// Gets the approval state of a supplier invoice (Laravel "InvoiceApprovalController::show").
/// </summary>
/// <param name="Id">The invoice.</param>
public sealed record GetSupplierInvoiceApprovalQuery(Guid Id) : IQuery<SupplierInvoiceApprovalDto>;

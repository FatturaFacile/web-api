// <copyright file="SubmitSupplierInvoiceApprovalCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.SupplierInvoiceApprovals;

/// <summary>
/// Submits a supplier invoice for approval (Laravel "InvoiceApprovalController::submit"). The caller becomes the maker. Below every
/// threshold the invoice clears at once.
/// </summary>
/// <param name="Id">The invoice.</param>
/// <param name="CostCenterId">The cost center the approval is chosen by.</param>
public sealed record SubmitSupplierInvoiceApprovalCommand(Guid Id, Guid? CostCenterId) : ICommand<SupplierInvoiceApprovalDto>, ITransactionalRequest;

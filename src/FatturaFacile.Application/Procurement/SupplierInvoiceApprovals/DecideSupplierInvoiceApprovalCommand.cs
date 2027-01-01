// <copyright file="DecideSupplierInvoiceApprovalCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.SupplierInvoiceApprovals;

/// <summary>
/// Approves or rejects a supplier invoice in approval: the vote of the caller on the pending step of its workflow.
/// </summary>
/// <param name="Id">The invoice.</param>
/// <param name="Approve"><see langword="true"/> to approve, <see langword="false"/> to reject.</param>
/// <param name="Comment">The comment.</param>
public sealed record DecideSupplierInvoiceApprovalCommand(Guid Id, bool Approve, string? Comment) : ICommand<SupplierInvoiceApprovalDto>, ITransactionalRequest;

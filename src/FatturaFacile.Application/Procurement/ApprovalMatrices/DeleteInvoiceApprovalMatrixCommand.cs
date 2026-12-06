// <copyright file="DeleteInvoiceApprovalMatrixCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.ApprovalMatrices;

/// <summary>
/// Deactivates an approval matrix of supplier invoices ("DELETE /invoice-approvals/matrices/{id}").
/// </summary>
/// <param name="Id">The matrix.</param>
public sealed record DeleteInvoiceApprovalMatrixCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;

// <copyright file="CreateInvoiceApprovalMatrixCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.ApprovalMatrices;

/// <summary>
/// Creates an approval matrix of supplier invoices ("POST /invoice-approvals/matrices").
/// </summary>
/// <param name="Input">The matrix fields.</param>
public sealed record CreateInvoiceApprovalMatrixCommand(ApprovalMatrixInput Input) : ICommand<InvoiceApprovalMatrixDto>, ITransactionalRequest;

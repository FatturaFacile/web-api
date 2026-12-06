// <copyright file="ListInvoiceApprovalMatricesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.ApprovalMatrices;

/// <summary>
/// Lists the active approval matrices of supplier invoices ("GET /invoice-approvals/matrices").
/// </summary>
public sealed record ListInvoiceApprovalMatricesQuery : IQuery<IReadOnlyList<InvoiceApprovalMatrixDto>>;

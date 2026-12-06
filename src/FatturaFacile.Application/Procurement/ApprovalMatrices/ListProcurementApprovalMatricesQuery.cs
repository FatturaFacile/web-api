// <copyright file="ListProcurementApprovalMatricesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.ApprovalMatrices;

/// <summary>
/// Lists the active approval matrices of purchase orders and requisitions ("GET /procurement/approval-matrices").
/// </summary>
public sealed record ListProcurementApprovalMatricesQuery : IQuery<IReadOnlyList<ApprovalMatrixDto>>;

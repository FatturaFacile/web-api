// <copyright file="CreateProcurementApprovalMatrixCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.ApprovalMatrices;

/// <summary>
/// Creates an approval matrix of purchase orders or requisitions ("POST /procurement/approval-matrices").
/// </summary>
/// <param name="Input">The matrix fields.</param>
public sealed record CreateProcurementApprovalMatrixCommand(ApprovalMatrixInput Input) : ICommand<ApprovalMatrixDto>, ITransactionalRequest;

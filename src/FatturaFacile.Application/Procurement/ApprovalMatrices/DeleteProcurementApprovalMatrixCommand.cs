// <copyright file="DeleteProcurementApprovalMatrixCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.ApprovalMatrices;

/// <summary>
/// Deactivates and deletes an approval matrix of purchase orders or requisitions ("DELETE /procurement/approval-matrices/{id}").
/// </summary>
/// <param name="Id">The matrix.</param>
public sealed record DeleteProcurementApprovalMatrixCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;

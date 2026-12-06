// <copyright file="ApproveCommissionStatementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Commissions;

/// <summary>
/// Approves a draft statement and tries to accrue it in the ledger ("POST
/// /api/v1/invoicing/commission-statements/{id}/approve"); a manager only. The command is not transactional on purpose: a
/// refusal of the ledger must not undo the approval.
/// </summary>
/// <param name="Id">The statement.</param>
public sealed record ApproveCommissionStatementCommand(Guid Id) : ICommand<CommissionStatementDto>;

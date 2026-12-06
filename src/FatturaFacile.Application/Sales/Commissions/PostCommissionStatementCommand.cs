// <copyright file="PostCommissionStatementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Commissions;

/// <summary>
/// Accrues in the ledger a statement that waits for it ("POST /api/v1/invoicing/commission-statements/{id}/post"); a manager
/// only. The command is not transactional on purpose: the reason of a refusal is stored on the statement before the request
/// fails with 422.
/// </summary>
/// <param name="Id">The statement.</param>
public sealed record PostCommissionStatementCommand(Guid Id) : ICommand<CommissionStatementDto>;

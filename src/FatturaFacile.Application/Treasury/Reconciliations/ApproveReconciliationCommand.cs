// <copyright file="ApproveReconciliationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.Reconciliations;

/// <summary>
/// Approves a bank reconciliation on behalf of the authenticated user.
/// </summary>
/// <param name="ReconciliationId">The reconciliation.</param>
public sealed record ApproveReconciliationCommand(Guid ReconciliationId) : ICommand<BankReconciliationDto>, ITransactionalRequest;

// <copyright file="RunReconciliationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Reconciliations;

/// <summary>
/// Reconciles a control account with its subledger (Laravel "ReconciliationController@store").
/// </summary>
/// <param name="ReconciliationType">The kind of reconciliation.</param>
/// <param name="FiscalPeriodId">The fiscal period, as sent.</param>
public sealed record RunReconciliationCommand(string? ReconciliationType, string? FiscalPeriodId) : ICommand<ReconciliationRunDto>, ITransactionalRequest;

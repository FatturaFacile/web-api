// <copyright file="DeleteBankReconciliationRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Banking.Rules;

/// <summary>
/// Deletes a bank reconciliation rule ("DELETE /api/v1/banking/reconciliation-rules/{ruleId}"). The lines it categorised keep their
/// category.
/// </summary>
/// <param name="Id">The rule identifier.</param>
public sealed record DeleteBankReconciliationRuleCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;

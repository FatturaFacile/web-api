// <copyright file="ReconciliationRepositories.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.Reconciliations;

/// <summary>
/// The repositories of the bank reconciliations, grouped to keep the constructors of the handlers small.
/// </summary>
/// <param name="Statements">The statements.</param>
/// <param name="Lines">The statement lines.</param>
/// <param name="BankAccounts">The bank accounts.</param>
/// <param name="Reconciliations">The reconciliations.</param>
/// <param name="Matches">The matches.</param>
/// <param name="PaymentLines">The payments of the batches.</param>
public sealed record ReconciliationRepositories(
    IRepository<BankStatement> Statements,
    IRepository<BankStatementLine> Lines,
    IRepository<BankAccount> BankAccounts,
    IRepository<BankReconciliation> Reconciliations,
    IRepository<ReconciliationMatch> Matches,
    IRepository<PaymentLine> PaymentLines);

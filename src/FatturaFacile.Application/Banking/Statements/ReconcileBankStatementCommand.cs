// <copyright file="ReconcileBankStatementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Banking.Statements;

/// <summary>
/// Reconciles the open lines of a statement automatically ("POST /api/v1/banking/statements/{id}/reconcile").
/// </summary>
/// <param name="Id">The statement identifier.</param>
public sealed record ReconcileBankStatementCommand(Guid Id) : ICommand<BankStatementDto>, ITransactionalRequest;

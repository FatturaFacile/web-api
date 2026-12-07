// <copyright file="GetBankStatementQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Banking.Statements;

/// <summary>
/// Gets a bank statement with its lines ("GET /api/v1/banking/statements/{id}").
/// </summary>
/// <param name="Id">The statement identifier.</param>
public sealed record GetBankStatementQuery(Guid Id) : IQuery<BankStatementDto>;

// <copyright file="AutoMatchBankLinesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Banking.Statements;

/// <summary>
/// Reconciles the open lines of every statement of the company ("POST /api/v1/treasury/reconciliation/auto-match").
/// </summary>
public sealed record AutoMatchBankLinesCommand : ICommand<BankAutoMatchDto>, ITransactionalRequest;

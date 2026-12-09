// <copyright file="ApproveStatementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AgentCommissions.Statements;

/// <summary>
/// Approves a draft statement for payment.
/// </summary>
/// <param name="Id">The statement.</param>
public sealed record ApproveStatementCommand(Guid Id) : ICommand<StatementDto>, ITransactionalRequest;

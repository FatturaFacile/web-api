// <copyright file="GenerateStatementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AgentCommissions.Statements;

/// <summary>
/// Draws up the statement of an agent for a period: it settles every commission that is eligible at the end of the period and not
/// paid yet, and moves the yearly Enasarco and FIRR balance of the agent.
/// </summary>
public sealed record GenerateStatementCommand : StatementPeriodFields, ICommand<StatementDto>, ITransactionalRequest;

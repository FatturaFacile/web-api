// <copyright file="VoidStatementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AgentCommissions.Statements;

/// <summary>
/// Voids a draft or approved statement: its lines go back to the ledger and its effect on the yearly balance is taken back.
/// </summary>
/// <param name="Id">The statement.</param>
public sealed record VoidStatementCommand(Guid Id) : ICommand<StatementDto>, ITransactionalRequest;

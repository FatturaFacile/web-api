// <copyright file="GetStatementQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.AgentCommissions.Statements;

/// <summary>
/// Gets a commission statement with its lines.
/// </summary>
/// <param name="Id">The statement.</param>
public sealed record GetStatementQuery(Guid Id) : IRequest<StatementDto>;

// <copyright file="ListStatementsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.AgentCommissions.Statements;

/// <summary>
/// Lists the commission statements of a selection; a blank filter is ignored.
/// </summary>
/// <param name="AgentProfileId">Only this agent profile.</param>
/// <param name="Status">Only this status (any text, like the PHP filter).</param>
/// <param name="Year">Only statements whose period ends in this year, 2000 to 2100.</param>
/// <param name="PerPage">The page size, 1 to 200; 25 when blank.</param>
/// <param name="Page">The page; the first when blank or not a positive whole number.</param>
public sealed record ListStatementsQuery(string? AgentProfileId, string? Status, string? Year, string? PerPage, string? Page) : IRequest<StatementPageDto>;

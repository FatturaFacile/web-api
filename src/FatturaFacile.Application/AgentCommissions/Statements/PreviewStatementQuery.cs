// <copyright file="PreviewStatementQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.AgentCommissions.Statements;

/// <summary>
/// Previews the statement of an agent for a period without saving it.
/// </summary>
public sealed record PreviewStatementQuery : StatementPeriodFields, IRequest<StatementPreviewDto>;

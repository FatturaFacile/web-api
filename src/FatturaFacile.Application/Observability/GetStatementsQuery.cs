// <copyright file="GetStatementsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>The statement statistics of the database.</summary>
public sealed record GetStatementsQuery : IRequest<StatementReportDto>;

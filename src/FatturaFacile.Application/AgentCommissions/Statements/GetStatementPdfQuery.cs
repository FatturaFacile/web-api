// <copyright file="GetStatementPdfQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AgentCommissions.Exports;
using MediatR;

namespace FatturaFacile.Application.AgentCommissions.Statements;

/// <summary>
/// Gets the PDF of a statement, in the language of the request.
/// </summary>
/// <param name="Id">The statement.</param>
public sealed record GetStatementPdfQuery(Guid Id) : IRequest<AgentExportFile>;

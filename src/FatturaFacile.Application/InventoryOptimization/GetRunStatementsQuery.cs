// <copyright file="GetRunStatementsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The get run statements query.</summary>
/// <param name="RunId">The run id.</param>
public sealed record GetRunStatementsQuery(Guid RunId) : IRequest<IReadOnlyList<MemberStatementDto>>;

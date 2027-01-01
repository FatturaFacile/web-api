// <copyright file="ListOwnStatementsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The list own statements query.</summary>
public sealed record ListOwnStatementsQuery : IRequest<IReadOnlyList<OwnStatementDto>>;

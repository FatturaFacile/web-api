// <copyright file="StatementPageDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AgentCommissions.Statements;

/// <summary>
/// A page of the statement listing.
/// </summary>
/// <param name="Items">The statements of the page.</param>
/// <param name="CurrentPage">The page.</param>
/// <param name="LastPage">The last page.</param>
/// <param name="PerPage">The page size.</param>
/// <param name="Total">The number of statements of the selection.</param>
public sealed record StatementPageDto(IReadOnlyList<StatementDto> Items, int CurrentPage, int LastPage, int PerPage, int Total);

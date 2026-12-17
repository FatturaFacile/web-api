// <copyright file="KanbanColumnDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Wbs;

/// <summary>One column of the Kanban board.</summary>
/// <param name="Status">The status.</param>
/// <param name="Count">The number of items.</param>
/// <param name="Items">The items.</param>
public sealed record KanbanColumnDto(string Status, int Count, IReadOnlyList<KanbanItemDto> Items);

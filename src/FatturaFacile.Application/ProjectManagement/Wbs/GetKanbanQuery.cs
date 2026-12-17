// <copyright file="GetKanbanQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Wbs;

/// <summary>Groups the leaf work items by status.</summary>
/// <param name="ProjectId">The project.</param>
public sealed record GetKanbanQuery(Guid ProjectId) : IRequest<IReadOnlyList<KanbanColumnDto>>;

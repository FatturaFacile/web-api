// <copyright file="WbsMove.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Wbs;

/// <summary>One move of a reorder.</summary>
/// <param name="Id">The node.</param>
/// <param name="ParentNodeId">The new parent; absent keeps it, null is the top level.</param>
/// <param name="SortOrder">The position among the siblings.</param>
public sealed record WbsMove(Guid? Id, Optional<Guid?> ParentNodeId, int? SortOrder);

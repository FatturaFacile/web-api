// <copyright file="ReorderWbsNodesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Wbs;

/// <summary>Applies several moves of WBS nodes at once.</summary>
/// <param name="ProjectId">The project.</param>
/// <param name="Nodes">The moves.</param>
public sealed record ReorderWbsNodesCommand(Guid ProjectId, IReadOnlyList<WbsMove> Nodes) : ICommand<IReadOnlyList<WbsNodeDto>>, ITransactionalRequest;

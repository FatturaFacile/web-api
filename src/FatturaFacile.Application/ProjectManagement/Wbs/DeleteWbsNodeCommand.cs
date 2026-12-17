// <copyright file="DeleteWbsNodeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Wbs;

/// <summary>Deletes a node of the WBS with its subtree and links.</summary>
/// <param name="ProjectId">The project.</param>
/// <param name="NodeId">The node.</param>
public sealed record DeleteWbsNodeCommand(Guid ProjectId, Guid NodeId) : ICommand<Unit>, ITransactionalRequest;

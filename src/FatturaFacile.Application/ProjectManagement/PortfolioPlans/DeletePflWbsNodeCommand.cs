// <copyright file="DeletePflWbsNodeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>Deletes a WBS node with its descendants and their links.</summary>
/// <param name="ProjectId">The project.</param>
/// <param name="NodeId">The node.</param>
public sealed record DeletePflWbsNodeCommand(Guid ProjectId, Guid NodeId) : ICommand<Unit>, ITransactionalRequest;

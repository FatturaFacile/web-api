// <copyright file="RecalculatePflCriticalPathCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>Recalculates the roll-up and the critical path of a project.</summary>
/// <param name="ProjectId">The project.</param>
public sealed record RecalculatePflCriticalPathCommand(Guid ProjectId) : ICommand<Unit>, ITransactionalRequest;

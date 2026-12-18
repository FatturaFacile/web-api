// <copyright file="DeletePflDependencyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>Removes a link between two WBS nodes.</summary>
/// <param name="ProjectId">The project.</param>
/// <param name="DependencyId">The link.</param>
public sealed record DeletePflDependencyCommand(Guid ProjectId, Guid DependencyId) : ICommand<Unit>, ITransactionalRequest;

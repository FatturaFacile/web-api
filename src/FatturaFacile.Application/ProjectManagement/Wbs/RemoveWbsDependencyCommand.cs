// <copyright file="RemoveWbsDependencyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Wbs;

/// <summary>Removes a WBS link.</summary>
/// <param name="ProjectId">The project.</param>
/// <param name="DependencyId">The link.</param>
public sealed record RemoveWbsDependencyCommand(Guid ProjectId, Guid DependencyId) : ICommand<Unit>, ITransactionalRequest;

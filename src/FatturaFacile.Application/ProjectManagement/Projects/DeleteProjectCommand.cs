// <copyright file="DeleteProjectCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Projects;

/// <summary>Deletes a draft project.</summary>
/// <param name="Id">The project.</param>
public sealed record DeleteProjectCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;

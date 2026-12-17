// <copyright file="RemoveTaskDependencyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Tasks;

/// <summary>Removes a link between two tasks.</summary>
/// <param name="Id">The link.</param>
public sealed record RemoveTaskDependencyCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;

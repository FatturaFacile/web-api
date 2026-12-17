// <copyright file="DeleteTaskCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Tasks;

/// <summary>Deletes a task with its links and assignments.</summary>
/// <param name="Id">The task.</param>
public sealed record DeleteTaskCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;

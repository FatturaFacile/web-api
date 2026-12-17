// <copyright file="UnassignTaskCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Tasks;

/// <summary>Removes a person from a task.</summary>
/// <param name="Id">The assignment.</param>
public sealed record UnassignTaskCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;

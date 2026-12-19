// <copyright file="DeleteGoalCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Goals;

/// <summary>Deletes a goal and its key results; its child goals become top goals.</summary>
/// <param name="Id">The goal.</param>
public sealed record DeleteGoalCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;

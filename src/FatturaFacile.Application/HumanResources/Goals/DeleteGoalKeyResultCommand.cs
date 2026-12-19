// <copyright file="DeleteGoalKeyResultCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Goals;

/// <summary>Deletes a key result; the goal progress is recomputed.</summary>
/// <param name="Id">The key result.</param>
public sealed record DeleteGoalKeyResultCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;

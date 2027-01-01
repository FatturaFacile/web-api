// <copyright file="CompleteRtiCycleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Records the outcome of a cycle.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Input">The input.</param>
public sealed record CompleteRtiCycleCommand(Guid Id, RtiCompleteCycleInput Input) : ICommand<RtiCycleDto>, ITransactionalRequest;

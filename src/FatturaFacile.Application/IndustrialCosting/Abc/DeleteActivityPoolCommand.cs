// <copyright file="DeleteActivityPoolCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.IndustrialCosting.Abc;

/// <summary>Deletes an activity pool.</summary>
/// <param name="Id">The pool.</param>
public sealed record DeleteActivityPoolCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;

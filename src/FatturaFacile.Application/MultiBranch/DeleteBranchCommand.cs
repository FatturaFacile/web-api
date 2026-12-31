// <copyright file="DeleteBranchCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Deletes a branch that has issued no document.</summary>
/// <param name="Id">The branch.</param>
public sealed record DeleteBranchCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;

// <copyright file="DeletePolicyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DebtCollection.Policies;

/// <summary>Deletes a dunning policy and its levels.</summary>
/// <param name="Id">The policy.</param>
public sealed record DeletePolicyCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;

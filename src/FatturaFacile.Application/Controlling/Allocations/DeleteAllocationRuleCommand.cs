// <copyright file="DeleteAllocationRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Controlling.Allocations;

/// <summary>Deletes an allocation rule (soft delete).</summary>
/// <param name="Id">The rule.</param>
public sealed record DeleteAllocationRuleCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;

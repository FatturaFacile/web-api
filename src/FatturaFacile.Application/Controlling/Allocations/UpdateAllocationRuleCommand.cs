// <copyright file="UpdateAllocationRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Controlling.Allocations;

/// <summary>Changes an allocation rule.</summary>
public sealed record UpdateAllocationRuleCommand : AllocationRuleFields, ICommand<AllocationRuleDto>, ITransactionalRequest
{
    /// <summary>Gets the rule.</summary>
    public Guid Id { get; init; }
}

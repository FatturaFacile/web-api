// <copyright file="CreateAllocationRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Controlling.Allocations;

/// <summary>Creates an allocation rule.</summary>
public sealed record CreateAllocationRuleCommand : AllocationRuleFields, ICommand<AllocationRuleDto>, ITransactionalRequest;

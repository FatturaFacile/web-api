// <copyright file="UpdateAllocationDriverCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.IndustrialCosting.Drivers;

/// <summary>Changes an own allocation driver.</summary>
public sealed record UpdateAllocationDriverCommand : AllocationDriverFields, ICommand<AllocationDriverDto>, ITransactionalRequest
{
    /// <summary>Gets the driver.</summary>
    public Guid Id { get; init; }
}

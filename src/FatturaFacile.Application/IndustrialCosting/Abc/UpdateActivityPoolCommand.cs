// <copyright file="UpdateActivityPoolCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.IndustrialCosting.Abc;

/// <summary>Changes an activity pool.</summary>
public sealed record UpdateActivityPoolCommand : ActivityPoolFields, ICommand<ActivityPoolDto>, ITransactionalRequest
{
    /// <summary>Gets the pool.</summary>
    public Guid Id { get; init; }
}

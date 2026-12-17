// <copyright file="UpdatePositionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Organization;

/// <summary>Changes a position; only the sent values change.</summary>
public sealed record UpdatePositionCommand : PositionFields, ICommand<PositionDto>, ITransactionalRequest
{
    /// <summary>Gets the position.</summary>
    public Guid Id { get; init; }
}

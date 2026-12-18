// <copyright file="UpdateRpProfileCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Changes a skill profile.</summary>
public sealed record UpdateRpProfileCommand : RpProfileFields, ICommand<RpProfileDto>, ITransactionalRequest
{
    /// <summary>Gets the profile.</summary>
    public Guid Id { get; init; }
}

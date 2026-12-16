// <copyright file="UpdateLocationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Locations;

/// <summary>Changes an asset location: only the fields sent change.</summary>
public sealed record UpdateLocationCommand : LocationFields, ICommand<AssetLocationDto>, ITransactionalRequest
{
    /// <summary>Gets the location.</summary>
    public Guid Id { get; init; }
}

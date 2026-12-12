// <copyright file="MergeLoadUnitCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// Merges a unit into another one of the same bin.
/// </summary>
/// <param name="LoadUnitId">The unit that is consumed.</param>
public sealed record MergeLoadUnitCommand(Guid LoadUnitId) : ICommand<LoadUnitDto>, ITransactionalRequest
{
    /// <summary>Gets the unit that receives the content.</summary>
    public Optional<Guid?> TargetLoadUnitId { get; init; }
}

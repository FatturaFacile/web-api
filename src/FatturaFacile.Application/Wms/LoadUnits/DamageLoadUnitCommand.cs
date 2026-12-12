// <copyright file="DamageLoadUnitCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// Declares a load unit damaged.
/// </summary>
/// <param name="LoadUnitId">The load unit.</param>
public sealed record DamageLoadUnitCommand(Guid LoadUnitId) : ICommand<LoadUnitDto>, ITransactionalRequest
{
    /// <summary>Gets the notes that replace the current ones.</summary>
    public Optional<string?> Notes { get; init; }
}

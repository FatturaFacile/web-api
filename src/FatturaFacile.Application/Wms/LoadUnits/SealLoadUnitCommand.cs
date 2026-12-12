// <copyright file="SealLoadUnitCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// Seals a load unit.
/// </summary>
/// <param name="LoadUnitId">The load unit.</param>
public sealed record SealLoadUnitCommand(Guid LoadUnitId) : ICommand<LoadUnitDto>, ITransactionalRequest
{
    /// <summary>Gets the seal number.</summary>
    public Optional<string?> SealNumber { get; init; }
}

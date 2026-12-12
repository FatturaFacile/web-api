// <copyright file="SplitLoadUnitCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// Moves quantities off a unit into a new unit of the same bin.
/// </summary>
/// <param name="LoadUnitId">The source unit.</param>
public sealed record SplitLoadUnitCommand(Guid LoadUnitId) : ICommand<LoadUnitDto>, ITransactionalRequest
{
    /// <summary>Gets the container type of the new unit.</summary>
    public Optional<string?> ContainerType { get; init; }

    /// <summary>Gets the quantities to move.</summary>
    public Optional<IReadOnlyList<SplitLineInput>?> Lines { get; init; }
}

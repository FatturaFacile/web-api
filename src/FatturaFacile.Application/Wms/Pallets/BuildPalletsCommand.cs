// <copyright file="BuildPalletsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.Pallets;

/// <summary>
/// Builds the planned pallets as load units.
/// </summary>
/// <param name="Criteria">The criteria.</param>
public sealed record BuildPalletsCommand(PalletCriteria Criteria) : ICommand<IReadOnlyList<PalletBuildDto>>, ITransactionalRequest
{
    /// <summary>Gets the bin the pallets are put in.</summary>
    public Optional<Guid?> BinId { get; init; }
}

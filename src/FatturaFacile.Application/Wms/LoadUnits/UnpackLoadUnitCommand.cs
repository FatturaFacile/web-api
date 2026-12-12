// <copyright file="UnpackLoadUnitCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// Takes stock out of a load unit ("POST /api/v1/wms/load-units/{id}/unpack").
/// </summary>
/// <param name="LoadUnitId">The unit.</param>
public sealed record UnpackLoadUnitCommand(Guid LoadUnitId) : ICommand<LoadUnitDto>, ITransactionalRequest
{
    /// <summary>Gets the stock item.</summary>
    public Optional<Guid?> StockItemId { get; init; }

    /// <summary>Gets the lot.</summary>
    public Optional<Guid?> LotId { get; init; }

    /// <summary>Gets the quantity.</summary>
    public Optional<decimal?> Quantity { get; init; }
}

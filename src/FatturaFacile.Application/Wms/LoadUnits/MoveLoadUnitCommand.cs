// <copyright file="MoveLoadUnitCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// Moves a unit with everything nested in it to a bin ("POST /api/v1/wms/load-units/{id}/move").
/// </summary>
/// <param name="LoadUnitId">The unit.</param>
public sealed record MoveLoadUnitCommand(Guid LoadUnitId) : ICommand<LoadUnitDto>, ITransactionalRequest
{
    /// <summary>Gets the destination bin.</summary>
    public Optional<Guid?> DestinationBinId { get; init; }

    /// <summary>Gets the barcode scanned on the source bin, to verify the operator stands there.</summary>
    public Optional<string?> ScannedSourceBarcode { get; init; }
}

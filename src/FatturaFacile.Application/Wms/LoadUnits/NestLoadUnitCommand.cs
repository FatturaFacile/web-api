// <copyright file="NestLoadUnitCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// Puts a unit inside a carrier unit ("POST /api/v1/wms/load-units/{id}/nest").
/// </summary>
/// <param name="LoadUnitId">The unit to nest.</param>
public sealed record NestLoadUnitCommand(Guid LoadUnitId) : ICommand<LoadUnitDto>, ITransactionalRequest
{
    /// <summary>Gets the carrier unit.</summary>
    public Optional<Guid?> TargetLoadUnitId { get; init; }
}

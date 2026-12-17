// <copyright file="StartQmcWorkOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.QualityMaintenance.WorkOrders;

/// <summary>Starts a scheduled work order.</summary>
public sealed record StartQmcWorkOrderCommand : ICommand<QmcWorkOrderDto>, ITransactionalRequest
{
    /// <summary>Gets the work order.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets a value indicating whether the work stops the asset (default: as planned).</summary>
    public Optional<bool?> StopsAsset { get; init; }
}

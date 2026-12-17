// <copyright file="LogQmcWorkOrderDowntimeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.QualityMaintenance.WorkOrders;

/// <summary>Adds minutes of measured downtime to a work order.</summary>
public sealed record LogQmcWorkOrderDowntimeCommand : ICommand<QmcWorkOrderDto>, ITransactionalRequest
{
    /// <summary>Gets the work order.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the minutes.</summary>
    public Optional<int?> Minutes { get; init; }
}

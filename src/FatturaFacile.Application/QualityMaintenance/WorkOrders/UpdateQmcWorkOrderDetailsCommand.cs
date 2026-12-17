// <copyright file="UpdateQmcWorkOrderDetailsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.QualityMaintenance.WorkOrders;

/// <summary>Changes the failure analysis, technicians and planning of an open work order.</summary>
public sealed record UpdateQmcWorkOrderDetailsCommand : QmcWorkOrderFields, ICommand<QmcWorkOrderDto>, ITransactionalRequest
{
    /// <summary>Gets the work order.</summary>
    public Guid Id { get; init; }
}

// <copyright file="CompleteQmcWorkOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AssetManagement.Maintenance;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.QualityMaintenance.WorkOrders;

/// <summary>Completes a work order whose mandatory tasks are done.</summary>
public sealed record CompleteQmcWorkOrderCommand : ICommand<QmcWorkOrderDto>, ITransactionalRequest
{
    /// <summary>Gets the completion of the asset module: work order, costs, downtime, meter and resolution.</summary>
    public CompleteWorkOrderCommand Completion { get; init; } = new();

    /// <summary>Gets the cause.</summary>
    public Optional<string?> Cause { get; init; }

    /// <summary>Gets the remedy.</summary>
    public Optional<string?> Remedy { get; init; }

    /// <summary>Gets the failure code.</summary>
    public Optional<string?> FailureCode { get; init; }
}

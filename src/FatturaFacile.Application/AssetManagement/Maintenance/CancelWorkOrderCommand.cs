// <copyright file="CancelWorkOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Maintenance;

/// <summary>Cancels a work order without issued parts.</summary>
public sealed record CancelWorkOrderCommand : ICommand<MaintenanceWorkOrderDto>, ITransactionalRequest
{
    /// <summary>Gets the work order.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the reason.</summary>
    public Optional<string?> Reason { get; init; }
}

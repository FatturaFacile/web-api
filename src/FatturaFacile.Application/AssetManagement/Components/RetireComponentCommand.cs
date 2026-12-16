// <copyright file="RetireComponentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Components;

/// <summary>Marks an active component replaced (the default), detached or failed (Laravel "RetireComponentRequest").</summary>
public sealed record RetireComponentCommand : ICommand<AssetComponentDto>, ITransactionalRequest
{
    /// <summary>Gets the asset.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the component.</summary>
    public Guid ComponentId { get; init; }

    /// <summary>Gets the new status: replaced, detached or failed.</summary>
    public Optional<string?> Status { get; init; }
}

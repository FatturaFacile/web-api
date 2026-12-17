// <copyright file="AllocationInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Costing;

/// <summary>A task share as sent.</summary>
public sealed record AllocationInput
{
    /// <summary>Gets the task.</summary>
    public Optional<Guid?> TaskId { get; init; }

    /// <summary>Gets the percentage.</summary>
    public Optional<decimal?> Percentage { get; init; }
}

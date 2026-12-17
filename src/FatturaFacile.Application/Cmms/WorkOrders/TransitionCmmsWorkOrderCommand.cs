// <copyright file="TransitionCmmsWorkOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Cmms.WorkOrders;

/// <summary>Moves a work order to another status.</summary>
public sealed record TransitionCmmsWorkOrderCommand : ICommand<CmmsWorkOrderSheetDto>, ITransactionalRequest
{
    /// <summary>Gets the work order.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the target status.</summary>
    public Optional<string?> To { get; init; }

    /// <summary>Gets why the order waits for parts.</summary>
    public Optional<string?> Notes { get; init; }

    /// <summary>Gets the root cause.</summary>
    public Optional<string?> RootCause { get; init; }

    /// <summary>Gets the resolution.</summary>
    public Optional<string?> ResolutionNotes { get; init; }

    /// <summary>Gets the failure mode.</summary>
    public Optional<string?> FailureMode { get; init; }

    /// <summary>Gets when the asset was restored.</summary>
    public Optional<DateTime?> RestoredAt { get; init; }
}

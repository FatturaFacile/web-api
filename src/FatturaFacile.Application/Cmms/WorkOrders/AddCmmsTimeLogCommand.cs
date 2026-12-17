// <copyright file="AddCmmsTimeLogCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Cmms.WorkOrders;

/// <summary>Books labour by hand.</summary>
public sealed record AddCmmsTimeLogCommand : ICommand<CmmsWorkOrderSheetDto>, ITransactionalRequest
{
    /// <summary>Gets the work order.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the start.</summary>
    public Optional<DateTime?> StartedAt { get; init; }

    /// <summary>Gets the end.</summary>
    public Optional<DateTime?> EndedAt { get; init; }

    /// <summary>Gets the note.</summary>
    public Optional<string?> Notes { get; init; }
}

// <copyright file="ApproveEntriesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Approves entries as project manager.</summary>
public sealed record ApproveEntriesCommand : ICommand<ApprovedCountDto>, ITransactionalRequest
{
    /// <summary>Gets the entries.</summary>
    public IReadOnlyList<Guid> EntryIds { get; init; } = [];

    /// <summary>Gets a value indicating whether one entry is named by the route.</summary>
    public bool ByRoute { get; init; }
}

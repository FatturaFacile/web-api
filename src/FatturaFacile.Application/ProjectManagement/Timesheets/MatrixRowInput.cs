// <copyright file="MatrixRowInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>A row sent by the grid.</summary>
public sealed record MatrixRowInput
{
    /// <summary>Gets the project.</summary>
    public Optional<Guid?> ProjectId { get; init; }

    /// <summary>Gets the WBS node.</summary>
    public Optional<Guid?> WbsNodeId { get; init; }

    /// <summary>Gets the ticket.</summary>
    public Optional<Guid?> TicketId { get; init; }

    /// <summary>Gets the activity type.</summary>
    public Optional<string?> ActivityTypeCode { get; init; }

    /// <summary>Gets the billability.</summary>
    public Optional<bool?> IsBillable { get; init; }

    /// <summary>Gets the cells.</summary>
    public IReadOnlyList<MatrixCellInput> Cells { get; init; } = [];
}

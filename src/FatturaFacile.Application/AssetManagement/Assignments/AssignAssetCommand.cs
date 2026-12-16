// <copyright file="AssignAssetCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Assignments;

/// <summary>Assigns an asset to an employee, department, project or site; the previous active assignment is returned (Laravel "AssignAssetRequest").</summary>
public sealed record AssignAssetCommand : ICommand<AssetAssignmentDto>, ITransactionalRequest
{
    /// <summary>Gets the asset.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the kind of assignee: employee, department, project, site or vehicle_operator.</summary>
    public Optional<string?> AssigneeType { get; init; }

    /// <summary>Gets the assignee.</summary>
    public Optional<Guid?> AssigneeId { get; init; }

    /// <summary>Gets the name of the assignee (up to 180 characters).</summary>
    public Optional<string?> AssigneeName { get; init; }

    /// <summary>Gets the department.</summary>
    public Optional<Guid?> DepartmentId { get; init; }

    /// <summary>Gets the project.</summary>
    public Optional<Guid?> ProjectId { get; init; }

    /// <summary>Gets the location; the location of the asset when left out.</summary>
    public Optional<Guid?> LocationId { get; init; }

    /// <summary>Gets the date the assignment starts; today when left out.</summary>
    public Optional<DateOnly?> AssignedAt { get; init; }

    /// <summary>Gets the date the asset is expected back, not before the start.</summary>
    public Optional<DateOnly?> ExpectedReturnAt { get; init; }

    /// <summary>Gets the notes (up to 2000 characters).</summary>
    public Optional<string?> Notes { get; init; }
}

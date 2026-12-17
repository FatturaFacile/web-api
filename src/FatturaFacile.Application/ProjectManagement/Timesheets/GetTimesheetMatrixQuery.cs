// <copyright file="GetTimesheetMatrixQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Reads a weekly grid.</summary>
public sealed record GetTimesheetMatrixQuery : IQuery<MatrixDto>
{
    /// <summary>Gets the ISO week.</summary>
    public string? Week { get; init; }

    /// <summary>Gets the person, the caller when empty.</summary>
    public Guid? EmployeeId { get; init; }
}

// <copyright file="GetReconciliationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Compares attendance and project hours.</summary>
public sealed record GetReconciliationQuery : IQuery<ReconciliationDto>
{
    /// <summary>Gets the first day.</summary>
    public string? From { get; init; }

    /// <summary>Gets the last day.</summary>
    public string? To { get; init; }

    /// <summary>Gets the person, the caller when empty.</summary>
    public Guid? EmployeeId { get; init; }
}

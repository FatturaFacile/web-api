// <copyright file="GetUnbilledHoursQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Reads the billing queue.</summary>
public sealed record GetUnbilledHoursQuery : IQuery<UnbilledDto>
{
    /// <summary>Gets the project.</summary>
    public Guid? ProjectId { get; init; }

    /// <summary>Gets the last day worked.</summary>
    public string? UpTo { get; init; }
}

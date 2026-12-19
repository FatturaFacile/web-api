// <copyright file="PayrollRunEventDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>A step of the trail of a payroll run.</summary>
public sealed record PayrollRunEventDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the company.</summary>
    public Guid? TenantId { get; init; }

    /// <summary>Gets the payroll run.</summary>
    public Guid PayrollRunId { get; init; }

    /// <summary>Gets the action.</summary>
    public string Action { get; init; } = string.Empty;

    /// <summary>Gets the reason, when one was given.</summary>
    public string? Reason { get; init; }

    /// <summary>Gets the totals of the run at that time.</summary>
    public IReadOnlyDictionary<string, string> Totals { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);

    /// <summary>Gets who did it.</summary>
    public Guid? ActorId { get; init; }

    /// <summary>Gets the name of who did it.</summary>
    public string? ActorName { get; init; }

    /// <summary>Gets when it happened.</summary>
    public DateTime OccurredAt { get; init; }

    /// <summary>Gets when the row was created.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets a value indicating whether the row is shared by all the companies.</summary>
    public bool IsGeneric { get; init; }
}

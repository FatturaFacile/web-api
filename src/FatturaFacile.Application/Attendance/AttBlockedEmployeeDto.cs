// <copyright file="AttBlockedEmployeeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Attendance;

/// <summary>An employee whose month could not be closed.</summary>
public sealed record AttBlockedEmployeeDto
{
    /// <summary>Gets the person.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the reason.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the numbers of the reason.</summary>
    public IReadOnlyDictionary<string, object?> Context { get; init; } = new Dictionary<string, object?>(StringComparer.Ordinal);
}

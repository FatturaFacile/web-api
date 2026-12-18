// <copyright file="AttPresenceEmployeeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Attendance;

/// <summary>The presence of one employee.</summary>
public sealed record AttPresenceEmployeeDto
{
    /// <summary>Gets the person, the user of the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the name.</summary>
    public string FullName { get; init; } = string.Empty;

    /// <summary>Gets the number.</summary>
    public string EmployeeNumber { get; init; } = string.Empty;

    /// <summary>Gets the department.</summary>
    public Guid? DepartmentId { get; init; }

    /// <summary>Gets the state: working, break or out.</summary>
    public string State { get; init; } = string.Empty;

    /// <summary>Gets the instant of the last punch, null when out.</summary>
    public string? Since { get; init; }

    /// <summary>Gets the last punch.</summary>
    public string? LastEventType { get; init; }

    /// <summary>Gets a value indicating whether the last punch was inside a geofence, null when out or unchecked.</summary>
    public bool? IsWithinGeofence { get; init; }

    /// <summary>Gets the site of the last punch.</summary>
    public Guid? VirtualGeofenceSiteId { get; init; }
}

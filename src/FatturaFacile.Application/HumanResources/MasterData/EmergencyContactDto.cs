// <copyright file="EmergencyContactDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.MasterData;

/// <summary>The view of an emergency contact.</summary>
public sealed record EmergencyContactDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the relationship.</summary>
    public string? Relationship { get; init; }

    /// <summary>Gets the phone number.</summary>
    public string Phone { get; init; } = string.Empty;

    /// <summary>Gets the second phone number.</summary>
    public string? AlternatePhone { get; init; }

    /// <summary>Gets the e-mail address.</summary>
    public string? Email { get; init; }

    /// <summary>Gets the calling order.</summary>
    public int Priority { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }
}

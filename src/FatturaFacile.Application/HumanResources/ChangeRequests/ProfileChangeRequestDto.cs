// <copyright file="ProfileChangeRequestDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.HumanResources.ChangeRequests;

/// <summary>A change to their own record asked by an employee.</summary>
public sealed record ProfileChangeRequestDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the name of the employee.</summary>
    public string? EmployeeName { get; init; }

    /// <summary>Gets who asked.</summary>
    public Guid? RequestedByUserId { get; init; }

    /// <summary>Gets the group of fields.</summary>
    public string FieldGroup { get; init; } = string.Empty;

    /// <summary>Gets the proposed values.</summary>
    public JsonElement? ProposedPayload { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets who reviewed.</summary>
    public Guid? ReviewedByUserId { get; init; }

    /// <summary>Gets when it was reviewed.</summary>
    public DateTime? ReviewedAt { get; init; }

    /// <summary>Gets why it was rejected.</summary>
    public string? RejectionReason { get; init; }

    /// <summary>Gets when it was asked.</summary>
    public DateTime? CreatedAt { get; init; }
}

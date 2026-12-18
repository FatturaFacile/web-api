// <copyright file="OwnLeaveTypeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.SelfService;

/// <summary>A leave type as the employee sees it when asking for leave.</summary>
public sealed record OwnLeaveTypeDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the category.</summary>
    public string Category { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the leave is paid.</summary>
    public bool IsPaid { get; init; }

    /// <summary>Gets a value indicating whether the request needs an approval.</summary>
    public bool RequiresApproval { get; init; }

    /// <summary>Gets a value indicating whether the request needs an attachment.</summary>
    public bool RequiresAttachment { get; init; }

    /// <summary>Gets a value indicating whether the leave type is in use.</summary>
    public bool IsActive { get; init; }
}

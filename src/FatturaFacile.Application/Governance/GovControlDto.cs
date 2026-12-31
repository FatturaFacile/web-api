// <copyright file="GovControlDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Governance;

/// <summary>A control of the library with the state of its tests.</summary>
public sealed record GovControlDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the type.</summary>
    public string ControlType { get; init; } = string.Empty;

    /// <summary>Gets the frequency.</summary>
    public string Frequency { get; init; } = string.Empty;

    /// <summary>Gets the framework reference.</summary>
    public string? FrameworkReference { get; init; }

    /// <summary>Gets the owner.</summary>
    public Guid? OwnerId { get; init; }

    /// <summary>Gets the owner by name.</summary>
    public GovPersonDto? Owner { get; init; }

    /// <summary>Gets the state.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the date of the latest test.</summary>
    public DateOnly? LastTestedAt { get; init; }

    /// <summary>Gets the result of the latest test.</summary>
    public string? LastTestResult { get; init; }

    /// <summary>Gets the date the next test is due.</summary>
    public DateOnly? NextTestDueDate { get; init; }

    /// <summary>Gets a value indicating whether the test is late.</summary>
    public bool IsTestOverdue { get; init; }

    /// <summary>Gets the mitigated risks, on the single record only.</summary>
    public IReadOnlyList<Guid>? RiskIds { get; init; }

    /// <summary>Gets when it was added.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets when it last changed.</summary>
    public DateTime? UpdatedAt { get; init; }
}

// <copyright file="GovControlTestDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Governance;

/// <summary>One test of a control.</summary>
public sealed record GovControlTestDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the control.</summary>
    public Guid ControlId { get; init; }

    /// <summary>Gets the day of the test.</summary>
    public DateOnly TestedOn { get; init; }

    /// <summary>Gets the tester.</summary>
    public Guid? TesterId { get; init; }

    /// <summary>Gets the tester by name.</summary>
    public GovPersonDto? Tester { get; init; }

    /// <summary>Gets the result.</summary>
    public string Result { get; init; } = string.Empty;

    /// <summary>Gets the sample size.</summary>
    public int? SampleSize { get; init; }

    /// <summary>Gets the exceptions found.</summary>
    public int? ExceptionsFound { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets the evidence documents.</summary>
    public IReadOnlyList<Guid> EvidenceDocumentIds { get; init; } = [];

    /// <summary>Gets the finding raised by the test.</summary>
    public Guid? FindingId { get; init; }

    /// <summary>Gets when it was recorded.</summary>
    public DateTime? CreatedAt { get; init; }
}

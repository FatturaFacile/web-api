// <copyright file="RunbookDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Observability;

/// <summary>A runbook.</summary>
public sealed record RunbookDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the company.</summary>
    public Guid? TenantId { get; init; }

    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the summary.</summary>
    public string? Summary { get; init; }

    /// <summary>Gets the remediation steps.</summary>
    public IReadOnlyList<RunbookStepDto> Steps { get; init; } = [];

    /// <summary>Gets the diagnostic checks.</summary>
    public IReadOnlyList<RunbookDiagnosticDto> Diagnostics { get; init; } = [];

    /// <summary>Gets the escalation levels.</summary>
    public IReadOnlyList<EscalationLevelDto> Escalation { get; init; } = [];

    /// <summary>Gets the on-call rotation.</summary>
    public OncallDto? Oncall { get; init; }

    /// <summary>Gets the alert rules that use the runbook.</summary>
    public int RuleCount { get; init; }
}

// <copyright file="SaveRunbookCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>Creates a runbook, or replaces the one named by the route; omitted optional lists are kept.</summary>
public sealed record SaveRunbookCommand : IRequest<RunbookDto>
{
    /// <summary>Gets the runbook to change, from the route.</summary>
    [JsonIgnore]
    public Guid? Id { get; init; }

    /// <summary>Gets the title.</summary>
    public string? Title { get; init; }

    /// <summary>Gets the summary.</summary>
    public string? Summary { get; init; }

    /// <summary>Gets the company.</summary>
    public Guid? TenantId { get; init; }

    /// <summary>Gets the remediation steps.</summary>
    public IReadOnlyList<RunbookStepDto>? Steps { get; init; }

    /// <summary>Gets the diagnostic checks.</summary>
    public IReadOnlyList<RunbookDiagnosticDto>? Diagnostics { get; init; }

    /// <summary>Gets the escalation levels.</summary>
    public IReadOnlyList<EscalationLevelDto>? Escalation { get; init; }

    /// <summary>Gets the on-call rotation.</summary>
    public OncallDto? Oncall { get; init; }
}

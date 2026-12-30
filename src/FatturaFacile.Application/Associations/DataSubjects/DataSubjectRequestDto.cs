// <copyright file="DataSubjectRequestDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.DataSubjects;

/// <summary>A request of a data subject, with the protected fields revealed.</summary>
public sealed record DataSubjectRequestDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the right exercised.</summary>
    public string Kind { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the person of the registry.</summary>
    public Guid? MemberId { get; init; }

    /// <summary>Gets the name of the requester.</summary>
    public string? RequesterName { get; init; }

    /// <summary>Gets the contact of the requester.</summary>
    public string? RequesterContact { get; init; }

    /// <summary>Gets the details.</summary>
    public string? Details { get; init; }

    /// <summary>Gets the outcome.</summary>
    public string? Outcome { get; init; }

    /// <summary>Gets when the request arrived.</summary>
    public DateTime ReceivedAt { get; init; }

    /// <summary>Gets the deadline.</summary>
    public DateOnly DueOn { get; init; }

    /// <summary>Gets the extended deadline.</summary>
    public DateOnly? ExtendedDueOn { get; init; }

    /// <summary>Gets why the deadline was extended.</summary>
    public string? ExtensionReason { get; init; }

    /// <summary>Gets the report of the erasure.</summary>
    public ErasureReportDto? ErasureReport { get; init; }

    /// <summary>Gets the user who closed the request.</summary>
    public Guid? HandledBy { get; init; }

    /// <summary>Gets when the request was closed.</summary>
    public DateTime? CompletedAt { get; init; }
}

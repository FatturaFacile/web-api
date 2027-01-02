// <copyright file="SurveyDispatchDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CustomerSatisfaction;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// A survey invitation. The token of the public link is never exposed.
/// </summary>
public sealed record SurveyDispatchDto
{
    /// <summary>Gets the identifier.</summary>
    public required Guid Id { get; init; }

    /// <summary>Gets the rule.</summary>
    public required Guid SurveyTemplateId { get; init; }

    /// <summary>Gets the code of the rule.</summary>
    public string? TemplateCode { get; init; }

    /// <summary>Gets the instrument.</summary>
    public string? SurveyType { get; init; }

    /// <summary>Gets the customer.</summary>
    public required Guid CustomerId { get; init; }

    /// <summary>Gets the name of the customer.</summary>
    public string? CustomerName { get; init; }

    /// <summary>Gets the ERP event.</summary>
    public required string TriggerEvent { get; init; }

    /// <summary>Gets the kind of the source record.</summary>
    public string? SourceEntityType { get; init; }

    /// <summary>Gets the source record.</summary>
    public Guid? SourceEntityId { get; init; }

    /// <summary>Gets the channel.</summary>
    public required string Channel { get; init; }

    /// <summary>Gets the locale.</summary>
    public required string Locale { get; init; }

    /// <summary>Gets the status.</summary>
    public required string Status { get; init; }

    /// <summary>Gets why it was held back.</summary>
    public string? ThrottleReason { get; init; }

    /// <summary>Gets when it is due.</summary>
    public DateTime? ScheduledFor { get; init; }

    /// <summary>Gets when it was sent.</summary>
    public DateTime? SentAt { get; init; }

    /// <summary>Gets when it was answered.</summary>
    public DateTime? RespondedAt { get; init; }

    /// <summary>Gets the decision details.</summary>
    public required SurveyDispatchMetadata Metadata { get; init; }

    /// <summary>Gets the creation time.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the answer; filled when one invitation is read.</summary>
    public SurveyResponseDto? Response { get; init; }
}

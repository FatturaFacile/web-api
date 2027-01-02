// <copyright file="TriggerSurveyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CustomerSatisfaction;
using MediatR;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// Reports an ERP event that may trigger a survey.
/// </summary>
public sealed record TriggerSurveyCommand : IRequest<SurveyTriggerResult>
{
    /// <summary>Gets the event.</summary>
    public string? Event { get; init; }

    /// <summary>Gets the customer contact.</summary>
    public Guid? CustomerId { get; init; }

    /// <summary>Gets the kind of the source record.</summary>
    public string? SourceEntityType { get; init; }

    /// <summary>Gets the source record.</summary>
    public Guid? SourceEntityId { get; init; }

    /// <summary>Gets the wanted locale.</summary>
    public string? Locale { get; init; }

    /// <summary>Gets the dimensions of the event.</summary>
    public SurveyEventFacts Dimensions { get; init; } = new();
}

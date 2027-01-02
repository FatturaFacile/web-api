// <copyright file="SurveyTriggerContext.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CustomerSatisfaction;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// An ERP event that may trigger a survey.
/// </summary>
/// <param name="TriggerEvent">What happened.</param>
/// <param name="CustomerId">The customer contact.</param>
/// <param name="SourceEntityType">The kind of the source record.</param>
/// <param name="SourceEntityId">The source record.</param>
/// <param name="Locale">The wanted locale; null uses the one of the country of the customer.</param>
/// <param name="Facts">The dimensions of the event.</param>
public sealed record SurveyTriggerContext(
    string TriggerEvent,
    Guid CustomerId,
    string? SourceEntityType,
    Guid? SourceEntityId,
    string? Locale,
    SurveyEventFacts Facts);

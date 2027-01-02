// <copyright file="SurveyTriggerResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// The outcome of a reported event.
/// </summary>
/// <param name="Dispatch">The invitation created, throttled or suppressed; null when no rule matches.</param>
public sealed record SurveyTriggerResult(SurveyDispatchDto? Dispatch);

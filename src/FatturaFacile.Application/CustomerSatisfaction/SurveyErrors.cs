// <copyright file="SurveyErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// The failures of the customer satisfaction use cases.
/// </summary>
public static class SurveyErrors
{
    /// <summary>The rule does not exist in the active company.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException TemplateNotFound() =>
        new("survey_template_not_found", "Survey template not found.", parameters: null);

    /// <summary>The invitation does not exist in the active company.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException DispatchNotFound() =>
        new("survey_dispatch_not_found", "Survey dispatch not found.", parameters: null);
}

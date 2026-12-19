// <copyright file="OffboardingErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.HumanResources.Offboarding;

/// <summary>The errors of the offboarding templates.</summary>
public static class OffboardingErrors
{
    /// <summary>The offboarding template does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException TemplateNotFound() => new("hr_offboarding_template_not_found", "Offboarding template not found.", parameters: null);
}

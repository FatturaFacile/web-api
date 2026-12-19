// <copyright file="RecruitingErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>The errors of the recruiting settings.</summary>
public static class RecruitingErrors
{
    /// <summary>The stage or the locale of an e-mail template does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException EmailTemplateNotFound() => new("hr_recruiting_email_template_not_found", "Recruiting e-mail template not found.", parameters: null);
}

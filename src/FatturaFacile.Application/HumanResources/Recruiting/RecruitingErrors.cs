// <copyright file="RecruitingErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>The errors of the recruiting module.</summary>
public static class RecruitingErrors
{
    /// <summary>The stage or the locale of an e-mail template does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException EmailTemplateNotFound() => new("hr_recruiting_email_template_not_found", "Recruiting e-mail template not found.", parameters: null);

    /// <summary>The job posting does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException PostingNotFound() => new("hr_job_posting_not_found", "Job posting not found.", parameters: null);

    /// <summary>The job application does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException ApplicationNotFound() => new("hr_job_application_not_found", "Job application not found.", parameters: null);

    /// <summary>The onboarding template does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException OnboardingTemplateNotFound() => new("hr_onboarding_template_not_found", "Onboarding template not found.", parameters: null);

    /// <summary>The careers page does not exist or is switched off.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException CareersPageNotFound() => new("hr_careers_page_not_found", "Careers page not found.", parameters: null);

    /// <summary>The job posting is not open, so it takes no applications.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException PostingNotOpen() =>
        new("hr_job_posting_not_open", "job_posting_id", "The job posting is not open to applications.");

    /// <summary>The application has been decided already.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException ApplicationAlreadyClosed() =>
        new("hr_job_application_already_closed", "status", "The application is closed already.");

    /// <summary>The stage ends an application, so an application cannot be moved to it.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException StageClosesApplication() =>
        new("hr_job_application_closed_by_actions", "pipeline_stage_id", "A stage that ends the application can only be reached by rejecting or hiring.");
}

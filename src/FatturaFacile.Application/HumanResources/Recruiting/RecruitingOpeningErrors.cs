// <copyright file="RecruitingOpeningErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>The errors of the job openings, the careers jobs and the job offers.</summary>
public static class RecruitingOpeningErrors
{
    /// <summary>The job opening does not exist, or is not published on the careers page.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException OpeningNotFound() => new("hr_job_opening_not_found", "Job opening not found.", parameters: null);

    /// <summary>The job offer does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException OfferNotFound() => new("hr_job_offer_not_found", "Job offer not found.", parameters: null);

    /// <summary>The position has no vacant headcount for the opening.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException NoVacancy() => new("hr_recruiting_no_vacancy", "The position has no vacant headcount for this opening.");

    /// <summary>The opening cannot be published.</summary>
    /// <param name="reason">Why.</param>
    /// <returns>The exception to throw.</returns>
    public static ConflictException OpeningNotPublishable(string reason) => new("hr_job_opening_not_publishable", reason);

    /// <summary>The opening is closed already, or does not take applications.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException OpeningNotOpen() => new("hr_job_opening_not_open", "The job opening is not open for applications or hires.");

    /// <summary>The candidate applied to the opening already.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException DuplicateApplication() => new("hr_candidate_duplicate_application", "The candidate has already applied for this job opening.");

    /// <summary>The application was rejected, so its offer cannot be signed.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException OfferOfRejectedApplication() =>
        new("hr_candidate_invalid_stage_transition", "The application cannot be moved from 'rejected' to 'hired'.");

    /// <summary>The personal data of the candidate were erased, so the application cannot change.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException CandidateAnonymized() => new("hr_candidate_anonymized", "The candidate data has been anonymized and can no longer be changed.");

    /// <summary>The offer is not in a status that can be signed.</summary>
    /// <param name="status">The status of the offer.</param>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException OfferNotSignable(string status) =>
        new("hr_job_offer_not_signable", "offer", $"An offer in status '{status}' cannot be signed.");
}

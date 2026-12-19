// <copyright file="CandidateErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>The business errors of the candidate applications, their scorecards and offers.</summary>
public static class CandidateErrors
{
    /// <summary>Creates the error for a candidate application that does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException NotFound() => new("hr_candidate_application_not_found", "Candidate application not found.", parameters: null);

    /// <summary>Creates the error for a candidate without a stored CV.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException CvNotFound() => new("hr_candidate_cv_not_found", "No CV is available for this application.", parameters: null);

    /// <summary>Creates the error for a candidate who was hired already.</summary>
    /// <returns>The error.</returns>
    public static ConflictException AlreadyHired() => new("hr_candidate_already_hired", "The candidate has been hired already.");

    /// <summary>Creates the error for a move the pipeline does not allow.</summary>
    /// <param name="from">The stage left.</param>
    /// <param name="to">The stage asked for.</param>
    /// <returns>The error.</returns>
    public static ConflictException InvalidTransition(string from, string to) =>
        new("hr_candidate_invalid_stage_transition", $"The application cannot be moved from '{from}' to '{to}'.");

    /// <summary>Creates the error for a stage the company switched off.</summary>
    /// <param name="stage">The stage.</param>
    /// <returns>The error.</returns>
    public static ConflictException StageDisabled(string stage) => new("hr_candidate_stage_disabled", $"The stage '{stage}' is disabled in the recruiting settings.");

    /// <summary>Creates the error for a consent that ran out already.</summary>
    /// <returns>The error.</returns>
    public static ConflictException ConsentExpired() => new("hr_candidate_consent_expired", "The privacy consent of the candidate has expired and cannot be extended.");

    /// <summary>Creates the error for a hire without a signed offer.</summary>
    /// <returns>The error.</returns>
    public static ConflictException OfferNotSigned() => new("hr_candidate_offer_not_signed", "The candidate has no signed job offer.");

    /// <summary>Creates the error for a second open offer.</summary>
    /// <returns>The error.</returns>
    public static ConflictException OfferAlreadyExists() => new("hr_job_offer_already_exists", "The application has an active job offer already.");

    /// <summary>Creates the error for an offer that can no longer be declined.</summary>
    /// <param name="status">The status of the offer.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException OfferNotDeclinable(string status) =>
        new("hr_job_offer_not_declinable", "offer", $"An offer in status '{status}' cannot be declined.");
}

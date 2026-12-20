// <copyright file="OcrErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>The business errors of the document extraction.</summary>
public static class OcrErrors
{
    /// <summary>The job does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException JobNotFound() =>
        new("ocr_job_not_found", "Extraction job not found.", parameters: null);

    /// <summary>The file of the job cannot be read.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException SourceNotFound() =>
        new("ocr_source_not_found", "The source file of the job was not found.", parameters: null);

    /// <summary>The document of the job does not exist any more.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException DocumentNotFound() =>
        new("ocr_document_not_found", "The document of the job was not found.", parameters: null);

    /// <summary>The job is not waiting for a review.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException NotReviewable() =>
        new("ocr_job_not_reviewable", "Only a job that waits for a review can be edited or confirmed.");

    /// <summary>The job was already confirmed or rejected.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException Closed() =>
        new("ocr_job_closed", "The job was already confirmed or rejected.");

    /// <summary>The signed link of a source file is not valid or has expired.</summary>
    /// <returns>The exception to throw.</returns>
    public static ForbiddenAccessException InvalidSignature() =>
        new("ocr_source_invalid_signature", "The link is not valid or has expired.");

    /// <summary>The signature of a call of the mail gateway is not valid.</summary>
    /// <returns>The exception to throw.</returns>
    public static UnauthenticatedException InvalidInboundSignature() =>
        new("ocr_inbound_signature_invalid", "The signature of the call is not valid.");
}

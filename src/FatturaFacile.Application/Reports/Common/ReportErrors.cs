// <copyright file="ReportErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Reports.Common;

/// <summary>
/// The errors of the scheduled ERP reports.
/// </summary>
public static class ReportErrors
{
    /// <summary>The code of a request without a tenant context.</summary>
    public const string TenantRequiredCode = "missing_tenant_context";

    /// <summary>The code of a blacklist entry that does not exist.</summary>
    public const string BlacklistEntryNotFoundCode = "email_blacklist_entry_not_found";

    /// <summary>The code of a preference that does not exist.</summary>
    public const string PreferenceNotFoundCode = "report_preference_not_found";

    /// <summary>The code of a target user who is not a member of the company.</summary>
    public const string TargetUserNotMemberCode = "report_target_user_not_member";

    /// <summary>The code of an action reserved to the administrators.</summary>
    public const string AdministratorRequiredCode = "report_administrator_required";

    /// <summary>The code of a recipient on the suppression list.</summary>
    public const string RecipientBlacklistedCode = "report_recipient_blacklisted";

    /// <summary>The code of a test report requested too often.</summary>
    public const string TestRateLimitedCode = "report_test_rate_limited";

    /// <summary>The code of a link whose signature is not valid.</summary>
    public const string InvalidSignatureCode = "report_invalid_signature";

    /// <summary>Gets the error of a request outside a tenant context.</summary>
    /// <returns>The exception (HTTP 400).</returns>
    public static BadRequestException TenantRequired() => new(TenantRequiredCode, "A tenant context is required.");

    /// <summary>Gets the error of a blacklist entry that does not exist in the company.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException BlacklistEntryNotFound() => new(BlacklistEntryNotFoundCode, "The blacklist entry does not exist.", parameters: null);

    /// <summary>Gets the error of a preference that does not exist.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException PreferenceNotFound() => new(PreferenceNotFoundCode, "Notification preference not found.", parameters: null);

    /// <summary>Gets the error of a target user who is not a member of the company.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException TargetUserNotMember() => new(TargetUserNotMemberCode, "Target user is not a member of this tenant.", parameters: null);

    /// <summary>Gets the error of an action reserved to the administrators.</summary>
    /// <returns>The exception (HTTP 403).</returns>
    public static ForbiddenAccessException AdministratorRequired() =>
        new(AdministratorRequiredCode, "Only tenant administrators can trigger reports for other users.");

    /// <summary>Gets the error of a recipient on the suppression list.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException RecipientBlacklisted() =>
        new(RecipientBlacklistedCode, "Recipient email is on the suppression blacklist.");

    /// <summary>Gets the error of a test report requested too often.</summary>
    /// <param name="retryAfterSeconds">The seconds to wait.</param>
    /// <returns>The exception (HTTP 429).</returns>
    public static TooManyRequestsException TestRateLimited(int retryAfterSeconds) =>
        new(TestRateLimitedCode, "Please wait before sending another test report.", retryAfterSeconds);

    /// <summary>Gets the error of a link whose signature is not valid or expired.</summary>
    /// <returns>The exception (HTTP 403).</returns>
    public static ForbiddenAccessException InvalidSignature() => new(InvalidSignatureCode, "Invalid or expired signature.");
}

// <copyright file="ClmErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Clm.Common;

/// <summary>
/// The errors of the contract lifecycle management module.
/// </summary>
public static class ClmErrors
{
    /// <summary>The code of a contract that does not exist.</summary>
    public const string ContractNotFoundCode = "clm_contract_not_found";

    /// <summary>The code of a clause template that does not exist.</summary>
    public const string TemplateNotFoundCode = "clm_clause_template_not_found";

    /// <summary>The code of a linked record that does not exist.</summary>
    public const string LinkNotFoundCode = "clm_linked_record_not_found";

    /// <summary>The code of a global clause template that cannot be changed.</summary>
    public const string GlobalTemplateReadonlyCode = "clm_global_template_readonly";

    /// <summary>The code of a closed contract that cannot be edited.</summary>
    public const string ClosedContractCode = "clm_cannot_edit_closed_contract";

    /// <summary>The code of a contract that cannot be sent for signature in its state.</summary>
    public const string InvalidStatusForSignatureCode = "clm_invalid_status_for_signature";

    /// <summary>The code of a contract that is not waiting for a signature.</summary>
    public const string NotPendingSignatureCode = "clm_not_pending_signature";

    /// <summary>The code of a contract without an open signature workflow.</summary>
    public const string SignatureWorkflowMissingCode = "clm_signature_workflow_missing";

    /// <summary>The code of a primary signature that was already recorded.</summary>
    public const string PrimaryAlreadySignedCode = "clm_primary_signature_already_recorded";

    /// <summary>The code of a second signature that needs the primary one first.</summary>
    public const string PrimarySignatureRequiredCode = "clm_primary_signature_required_first";

    /// <summary>The code of a second signature a contract does not need.</summary>
    public const string DoubleSignatureNotRequiredCode = "clm_double_signature_not_required";

    /// <summary>The code of a second signature without the written confirmation.</summary>
    public const string ConfirmationRequiredCode = "clm_art_1341_confirmation_required";

    /// <summary>The code of a second signature that leaves onerous clauses out.</summary>
    public const string AllOnerousClausesRequiredCode = "clm_art_1341_all_onerous_clauses_required";

    /// <summary>The code of a termination notice a contract cannot receive in its state.</summary>
    public const string InvalidStatusForNoticeCode = "clm_invalid_status_for_notice";

    /// <summary>The code of a termination notice after the cancellation deadline.</summary>
    public const string NoticeAfterDeadlineCode = "clm_notice_after_cancellation_deadline";

    /// <summary>The code of a contract that cannot be renewed in its state.</summary>
    public const string CannotRenewCode = "clm_cannot_renew_in_status";

    /// <summary>The code of a perpetual contract that cannot be renewed.</summary>
    public const string PerpetualCannotRenewCode = "clm_perpetual_contract_cannot_renew";

    /// <summary>The code of a renewal without a term or a date.</summary>
    public const string RenewalTermRequiredCode = "clm_renewal_term_or_date_required";

    /// <summary>The code of a renewal that does not extend the contract.</summary>
    public const string NewEndDateMustBeLaterCode = "clm_new_end_date_must_be_later";

    /// <summary>The code of a record of another module that does not exist.</summary>
    public const string LinkedRecordUnknownCode = "clm_linked_record_unknown";

    /// <summary>The code of an obligation that does not exist.</summary>
    public const string ObligationNotFoundCode = "clm_obligation_not_found";

    /// <summary>The code of an obligation that was completed or waived already.</summary>
    public const string ObligationAlreadyClosedCode = "clm_obligation_already_closed";

    /// <summary>Gets the error of an obligation that does not exist in the company.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException ObligationNotFound() => new(ObligationNotFoundCode, "The obligation does not exist.", parameters: null);

    /// <summary>Gets the error of an obligation that is closed already.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException ObligationAlreadyClosed() =>
        new(ObligationAlreadyClosedCode, "The obligation is already completed or waived.");

    /// <summary>Gets the error of a contract that does not exist in the company.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException ContractNotFound() => new(ContractNotFoundCode, "The contract does not exist.", parameters: null);

    /// <summary>Gets the error of a clause template that does not exist.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException TemplateNotFound() => new(TemplateNotFoundCode, "The clause template does not exist.", parameters: null);

    /// <summary>Gets the error of a linked record that does not exist in the contract.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException LinkNotFound() => new(LinkNotFoundCode, "The linked record does not exist.", parameters: null);

    /// <summary>Gets the error of a global clause template that cannot be changed.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException GlobalTemplateReadonly() =>
        new(GlobalTemplateReadonlyCode, "System global clause templates cannot be modified or deleted.");

    /// <summary>Gets the error of a terminated or expired contract that cannot be edited.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException ClosedContract() =>
        new(ClosedContractCode, "A terminated or expired contract cannot be modified.");

    /// <summary>Gets the error of a contract that is not a draft and cannot be sent for signature.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException InvalidStatusForSignature() =>
        new(InvalidStatusForSignatureCode, "Only Draft or InNegotiation contracts can be sent for e-signature.");

    /// <summary>Gets the error of a contract that is not waiting for a signature.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException NotPendingSignature() =>
        new(NotPendingSignatureCode, "The contract is not awaiting signature.");

    /// <summary>Gets the error of a contract without an open signature workflow.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException SignatureWorkflowMissing() =>
        new(SignatureWorkflowMissingCode, "No active e-signature workflow was found for this contract.");

    /// <summary>Gets the error of a primary signature that was recorded already.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException PrimaryAlreadySigned() =>
        new(PrimaryAlreadySignedCode, "The primary signature has already been recorded.");

    /// <summary>Gets the error of a second signature that comes before the primary one.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException PrimarySignatureRequired() =>
        new(PrimarySignatureRequiredCode, "The primary signature must be recorded before the Art. 1341 double signature.");

    /// <summary>Gets the error of a second signature a contract does not need.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException DoubleSignatureNotRequired() =>
        new(DoubleSignatureNotRequiredCode, "This contract does not require an Art. 1341 double signature.");

    /// <summary>Gets the error of a second signature without the written confirmation.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException ConfirmationRequired() =>
        new(ConfirmationRequiredCode, "Explicit written confirmation of onerous clauses (Art. 1341 c.c.) is required.");

    /// <summary>Gets the error of a second signature that leaves onerous clauses out.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException AllOnerousClausesRequired() =>
        new(AllOnerousClausesRequiredCode, "All onerous clauses on the contract must be explicitly acknowledged.");

    /// <summary>Gets the error of a termination notice a contract cannot receive in its state.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException InvalidStatusForNotice() =>
        new(InvalidStatusForNoticeCode, "Termination notice can only be recorded on Active or PendingSignature contracts.");

    /// <summary>Gets the error of a termination notice after the last valid cancellation date.</summary>
    /// <param name="deadline">The deadline.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException NoticeAfterDeadline(DateOnly deadline)
    {
        var text = deadline.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        return new BusinessRuleViolationException(
            NoticeAfterDeadlineCode,
            "Termination notice date is past the last valid cancellation deadline (" + text + ").",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["deadline"] = text });
    }

    /// <summary>Gets the error of a contract that cannot be renewed in its state.</summary>
    /// <param name="status">The state.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException CannotRenew(string status) =>
        new(CannotRenewCode, $"A contract in status {status} cannot be renewed.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status });

    /// <summary>Gets the error of a perpetual contract that cannot be renewed.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException PerpetualCannotRenew() =>
        new(PerpetualCannotRenewCode, "Perpetual contracts cannot be renewed.");

    /// <summary>Gets the error of a renewal without a term or a new end date.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException RenewalTermRequired() =>
        new(RenewalTermRequiredCode, "Either a renewal term in months or a new end date is required.");

    /// <summary>Gets the error of a renewal that does not extend the contract.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException NewEndDateMustBeLater() =>
        new(NewEndDateMustBeLaterCode, "The new end date must be after the current end date.");

    /// <summary>Gets the error of a record of another module that does not exist in the company.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException LinkedRecordUnknown() =>
        new(LinkedRecordUnknownCode, "The referenced external module record was not found for this tenant.");
}

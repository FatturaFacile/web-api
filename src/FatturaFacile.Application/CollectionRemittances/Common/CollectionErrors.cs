// <copyright file="CollectionErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.CollectionRemittances.Common;

/// <summary>The business errors of the collection remittances (Laravel "CollectionException").</summary>
public static class CollectionErrors
{
    /// <summary>The bank account does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException BankAccountNotFound() => new("collection_remittances_bank_account_not_found", "The bank account was not found.", parameters: null);

    /// <summary>The bank account named in a form does not exist.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException UnknownBankAccount() =>
        new("collection_remittances_bank_account_not_found", "company_bank_account_id", "The bank account was not found.");

    /// <summary>The customer named in a form does not exist.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException UnknownCustomer() => new("collection_remittances_customer_not_found", "customer_id", "The customer was not found.");

    /// <summary>The credit line does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException CreditLineNotFound() => new("collection_remittances_credit_line_not_found", "The credit line was not found.", parameters: null);

    /// <summary>The granted limit is below the drawn amount.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException LimitBelowUtilization() =>
        new("collection_remittances_limit_below_utilization", "granted_limit_amount", "The granted limit cannot be lower than the amount already used.");

    /// <summary>The mandate does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException MandateNotFound() => new("collection_remittances_mandate_not_found", "The mandate was not found.", parameters: null);

    /// <summary>The reference is already used.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException ReferenceTaken() =>
        new("collection_remittances_reference_taken", "unique_mandate_reference", "The unique mandate reference has already been taken.");

    /// <summary>The mandate cannot be changed.</summary>
    /// <param name="status">The status.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException MandateNotEditable(string status) => StatusError("mandate_not_editable", "The mandate cannot be changed in the status " + status + ".", status);

    /// <summary>The mandate cannot be activated.</summary>
    /// <param name="status">The status.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException MandateNotActivatable(string status) => StatusError("mandate_not_activatable", "The mandate cannot be activated in the status " + status + ".", status);

    /// <summary>Only an active mandate can be suspended.</summary>
    /// <param name="status">The status.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException MandateNotSuspendable(string status) => StatusError("mandate_not_suspendable", "The mandate cannot be suspended in the status " + status + ".", status);

    /// <summary>The mandate is already over.</summary>
    /// <param name="status">The status.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException MandateNotRevocable(string status) => StatusError("mandate_not_revocable", "The mandate cannot be revoked in the status " + status + ".", status);

    /// <summary>The signed document is missing.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException DocumentRequired() =>
        new("collection_remittances_mandate_document_required", "document", "The signed mandate document is required before the activation.");

    /// <summary>The B2B mandate is not registered at the debtor bank.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException BankMandateNotRegistered() =>
        new("collection_remittances_b2b_bank_mandate_not_registered", "bank_mandate_registered", "A SEPA B2B mandate must be registered at the debtor bank before it is used.");

    /// <summary>A B2B mandate needs a business debtor.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException BusinessDebtorRequired() =>
        new("collection_remittances_b2b_requires_business_debtor", "debtor_is_business", "A SEPA B2B mandate is for business debtors only.");

    /// <summary>The IBAN is not valid.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException InvalidIban() => new("collection_remittances_invalid_iban", "debtor_iban", "The IBAN is not valid.");

    /// <summary>The BIC is not valid.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException InvalidBic() => new("collection_remittances_invalid_bic", "debtor_bic", "The BIC is not valid.");

    /// <summary>The creditor identifier is not valid.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException InvalidCreditorIdentifier() =>
        new("collection_remittances_invalid_creditor_identifier", "creditor_identifier", "The creditor identifier is not valid.");

    /// <summary>LSV+ and BDD need a Swiss account.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException SwissIbanRequired() =>
        new("collection_remittances_swiss_debtor_iban_required", "debtor_iban", "LSV+ and BDD need a Swiss or Liechtenstein IBAN of the debtor.");

    /// <summary>The country cannot remit this type.</summary>
    /// <param name="type">The type.</param>
    /// <param name="country">The country.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException UnsupportedBatch(string type, string country) => new(
        "collection_remittances_unsupported_batch_for_country",
        "batch_type",
        "The remittance type " + type + " is not available for the country " + country + ".",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["type"] = type, ["country"] = country });

    /// <summary>The remittance does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException BatchNotFound() => new("collection_remittances_batch_not_found", "The remittance was not found.", parameters: null);

    /// <summary>The receivable does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException ItemNotFound() => new("collection_remittances_item_not_found", "The remitted receivable was not found.", parameters: null);

    /// <summary>The debit note does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException PenaltyNoteNotFound() => new("collection_remittances_penalty_note_not_found", "The debit note was not found.", parameters: null);

    /// <summary>The file does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException FileNotFound() => new("collection_remittances_file_not_found", "The file was not found.", parameters: null);

    /// <summary>The mode does not fit the type.</summary>
    /// <param name="type">The type.</param>
    /// <param name="mode">The mode.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException InvalidAccountingMode(string type, string mode) => new(
        "collection_remittances_invalid_accounting_mode",
        "accounting_mode",
        "The accounting mode " + mode + " is not allowed for " + type + ".",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["type"] = type, ["mode"] = mode });

    /// <summary>Some installments are not open.</summary>
    /// <param name="installments">The installments.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException InstallmentNotEligible(string installments) => new(
        "collection_remittances_installment_not_eligible",
        "installment_ids",
        "These installments cannot be remitted: " + installments + ".",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["installments"] = installments });

    /// <summary>No line can be drawn.</summary>
    /// <param name="facility">The facility.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException CreditLineMissing(string facility) => new(
        "collection_remittances_credit_line_missing",
        "bank_credit_line_id",
        "No valid credit line of type " + facility + " is available.",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["facility"] = facility });

    /// <summary>The limit is exceeded.</summary>
    /// <param name="available">The available.</param>
    /// <param name="requested">The requested.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException CreditLineExceeded(decimal available, decimal requested) => new(
        "collection_remittances_credit_line_exceeded",
        "bank_credit_line_id",
        string.Create(System.Globalization.CultureInfo.InvariantCulture, $"The credit line has {available:0.00} available, {requested:0.00} requested."),
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["available"] = available, ["requested"] = requested });

    /// <summary>The costs do not fit.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException CostsExceedResidual() => new(
        "collection_remittances_costs_exceed_residual",
        "advance_percentage",
        "The factoring costs exceed the residual after the advance.");

    /// <summary>Assigned without recourse.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException NoRecourse() => new(
        "collection_remittances_pro_soluto_no_recourse",
        "status",
        "A receivable assigned without recourse cannot be returned or recalled.");

    /// <summary>No file to submit.</summary>
    /// <param name="status">The status.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException BatchNotSubmittable(string status) => new(
        "collection_remittances_batch_not_submittable",
        "status",
        "The remittance cannot be submitted in the status " + status + ".",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status });

    /// <summary>Not open.</summary>
    /// <param name="status">The status.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException ItemNotRecallable(string status) => new(
        "collection_remittances_item_not_recallable",
        "status",
        "The receivable cannot be recalled in the status " + status + ".",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status });

    /// <summary>Wrong status of the note.</summary>
    /// <param name="status">The status.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException PenaltyNoteStatus(string status) => new(
        "collection_remittances_penalty_note_invalid_status",
        "status",
        "The debit note does not allow this in the status " + status + ".",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status });

    /// <summary>Nothing to process.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException NoReturnsFound() => new(
        "collection_remittances_no_returns_found",
        "file",
        "No returns were found.");

    /// <summary>Unreadable file.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException InvalidReturnFile() => new(
        "collection_remittances_invalid_return_file",
        "file",
        "The file is not a supported return file.");

    /// <summary>Format of another country.</summary>
    /// <param name="format">The format.</param>
    /// <param name="country">The country.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException UnsupportedReturnFormat(string format, string country) => new(
        "collection_remittances_unsupported_return_format",
        "format",
        "The return format " + format + " is not available for the country " + country + ".",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["format"] = format, ["country"] = country });

    /// <summary>No ABI and CAB.</summary>
    /// <param name="invoice">The invoice.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException MissingBankCoordinates(string invoice) => new(
        "collection_remittances_missing_debtor_bank_coordinates",
        "installment_ids",
        "The bank coordinates of the debtor are missing for the invoice " + invoice + ".",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["invoice"] = invoice });

    /// <summary>Data the file cannot carry.</summary>
    /// <param name="what">The what.</param>
    /// <param name="invoice">The invoice.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException InvalidFileData(string what, string invoice) => new(
        "collection_remittances_invalid_file_data",
        "installment_ids",
        "The data " + what + " of the invoice " + invoice + " cannot be written in the bank file.",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["what"] = what, ["invoice"] = invoice });

    /// <summary>The receivables miss data.</summary>
    /// <param name="errors">What is missing, by installment.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException ValidationFailed(IReadOnlyDictionary<string, IReadOnlyList<string>> errors)
    {
        ArgumentNullException.ThrowIfNull(errors);
        var list = string.Join("; ", errors.Select(e => e.Key + ": " + string.Join(", ", e.Value)));
        return new FieldRuleViolationException(
            "collection_remittances_remittance_validation_failed",
            "installment_ids",
            "The remittance cannot be created: " + list + ".",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["errors"] = list });
    }

    private static FieldRuleViolationException StatusError(string code, string message, string status) =>
        new("collection_remittances_" + code, "status", message, new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status });
}

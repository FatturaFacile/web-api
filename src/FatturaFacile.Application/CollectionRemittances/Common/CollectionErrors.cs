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

    private static FieldRuleViolationException StatusError(string code, string message, string status) =>
        new("collection_remittances_" + code, "status", message, new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status });
}

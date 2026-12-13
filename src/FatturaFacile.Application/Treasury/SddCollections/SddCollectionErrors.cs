// <copyright file="SddCollectionErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Treasury.SddCollections;

/// <summary>The errors of the SEPA Direct Debit collections.</summary>
public static class SddCollectionErrors
{
    /// <summary>Unknown batch.</summary>
    public const string BatchNotFoundCode = "treasury_sdd_batch_not_found";

    /// <summary>Unknown receivable.</summary>
    public const string ReceivableNotFoundCode = "treasury_sdd_receivable_not_found";

    /// <summary>The notice period can no longer be respected.</summary>
    public const string NoticeTooLateCode = "treasury_sdd_notice_too_late";

    /// <summary>The customer has no active mandate.</summary>
    public const string NoActiveMandateCode = "treasury_sdd_no_active_mandate";

    /// <summary>The creditor identifier is wrong.</summary>
    public const string CreditorIdInvalidCode = "treasury_sdd_creditor_id_invalid";

    /// <summary>The receivable cannot be collected.</summary>
    public const string NotCollectableCode = "treasury_sdd_receivable_not_collectable";

    /// <summary>A debit has no valid advance notice.</summary>
    public const string NoticeMissingCode = "treasury_sdd_prenotification_missing";

    /// <summary>Not a TARGET day.</summary>
    public const string NotBusinessDayCode = "treasury_sdd_collection_date_not_business_day";

    /// <summary>Too close to today.</summary>
    public const string DateTooSoonCode = "treasury_sdd_collection_date_too_soon";

    /// <summary>The batch is not a draft.</summary>
    public const string NotDraftCode = "treasury_sdd_batch_not_draft";

    /// <summary>A mandate of the batch can no longer be used.</summary>
    public const string MandateNotCollectableCode = "treasury_sdd_mandate_not_collectable";

    /// <summary>The batch has no file.</summary>
    public const string NotExportedCode = "treasury_sdd_batch_not_exported";

    /// <summary>The batch already left.</summary>
    public const string BatchSentCode = "treasury_sdd_batch_sent";

    /// <summary>The batch was not sent.</summary>
    public const string NotSubmittedCode = "treasury_sdd_batch_not_submitted";

    /// <summary>The file does not respect the schema.</summary>
    public const string InvalidFileCode = "treasury_sdd_batch_invalid_file";

    /// <summary>The creditor account is not in euro.</summary>
    public const string AccountNotEuroCode = "treasury_sdd_account_not_eur";

    /// <summary>Unknown batch.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException BatchNotFound() => new(BatchNotFoundCode, "The collection batch does not exist.", parameters: null);

    /// <summary>Unknown receivable.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException ReceivableNotFound() => new(ReceivableNotFoundCode, "The receivable does not exist.", parameters: null);

    /// <summary>The notice period can no longer be respected.</summary>
    /// <param name="days">The notice days of the mandate.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException NoticeTooLate(int days) =>
        new(NoticeTooLateCode, "collection_date", string.Create(CultureInfo.InvariantCulture, $"At least {days} days are needed before the collection date."), Parameters("days", days));

    /// <summary>The customer has no active mandate.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException NoActiveMandate() => new(NoActiveMandateCode, "receivable_item_id", "The customer has no active mandate.");

    /// <summary>The creditor identifier is wrong.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException CreditorIdInvalid() => new(CreditorIdInvalidCode, "creditor_identifier", "The SEPA creditor identifier is not valid.");

    /// <summary>The receivable cannot be collected.</summary>
    /// <param name="field">The field.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException NotCollectable(string field) => new(NotCollectableCode, field, "The receivable cannot be collected by direct debit.");

    /// <summary>A debit has no valid advance notice.</summary>
    /// <param name="field">The field.</param>
    /// <param name="document">The document number.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException NoticeMissing(string field, string document) =>
        new(NoticeMissingCode, field, $"There is no valid advance notice for document {document}.", Parameters("document", document));

    /// <summary>Not a TARGET day.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException NotBusinessDay() => new(NotBusinessDayCode, "collection_date", "The collection date must be a TARGET business day.");

    /// <summary>Too close to today.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException DateTooSoon() => new(DateTooSoonCode, "collection_date", "The collection date must be at least the next business day after today.");

    /// <summary>The batch is not a draft.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException NotDraft() => new(NotDraftCode, "status", "The batch is no longer a draft.");

    /// <summary>A mandate can no longer be used.</summary>
    /// <param name="reference">The mandate reference.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException MandateNotCollectable(string reference) =>
        new(MandateNotCollectableCode, "items", $"Mandate {reference} can no longer be used.", Parameters("reference", reference));

    /// <summary>The batch has no file.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException NotExported() => new(NotExportedCode, "status", "The batch has not been exported.");

    /// <summary>The batch already left.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException BatchSent() => new(BatchSentCode, "status", "The batch was already sent to the bank.");

    /// <summary>The batch was not sent.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException NotSubmitted() => new(NotSubmittedCode, "status", "The batch has not been sent to the bank.");

    /// <summary>The file does not respect the schema.</summary>
    /// <param name="error">The first violation.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException InvalidFile(string error) =>
        new(InvalidFileCode, "xml", $"The collection file is not valid: {error}", Parameters("error", error));

    /// <summary>The creditor account is not in euro.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException AccountNotEuro() => new(AccountNotEuroCode, "bank_account_id", "SEPA collections need a bank account in euro.");

    private static Dictionary<string, object?> Parameters(string name, object value) => new(StringComparer.Ordinal) { [name] = value };
}

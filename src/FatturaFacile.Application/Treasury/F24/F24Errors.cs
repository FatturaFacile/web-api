// <copyright file="F24Errors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>The business errors of the F24 delegations.</summary>
public static class F24Errors
{
    /// <summary>The code of the missing delegation.</summary>
    public const string NotFoundCode = "treasury_f24_not_found";

    /// <summary>The code of a change of a delegation that is not a draft any more.</summary>
    public const string NotEditableCode = "treasury_f24_not_editable";

    /// <summary>The code of an operation that needs the telematic file.</summary>
    public const string NotGeneratedCode = "treasury_f24_not_generated";

    /// <summary>The code of NotSubmittable.</summary>
    public const string NotSubmittableCode = "treasury_f24_not_submittable";

    /// <summary>The code of NotExported.</summary>
    public const string NotExportedCode = "treasury_f24_not_exported";

    /// <summary>The code of NotRejected.</summary>
    public const string NotRejectedCode = "treasury_f24_not_rejected";

    /// <summary>The code of NoReceipt.</summary>
    public const string NoReceiptCode = "treasury_f24_no_receipt";

    /// <summary>The code of BankAccountRequired.</summary>
    public const string BankAccountRequiredCode = "treasury_f24_bank_account_required";

    /// <summary>The code of CreditBelowUsed.</summary>
    public const string CreditBelowUsedCode = "treasury_f24_credit_below_used";

    /// <summary>The delegation does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException NotFound() => new(NotFoundCode, "The F24 delegation does not exist.", parameters: null);

    /// <summary>A generated or paid delegation cannot be changed.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException NotEditable() => new(NotEditableCode, "status", "A generated or paid F24 cannot be changed.");

    /// <summary>The telematic file has not been generated.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException NotGenerated() => new(NotGeneratedCode, "status", "The F24 file has not been generated yet.");

    /// <summary>Only a generated F24 can be submitted.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException NotSubmittable() => new(NotSubmittableCode, "status", "Only a generated F24 can be submitted.");

    /// <summary>The F24 has not been exported yet.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException NotExported() => new(NotExportedCode, "status", "The F24 has not been exported yet.");

    /// <summary>Only a rejected F24 can be reopened.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException NotRejected() => new(NotRejectedCode, "status", "Only a rejected F24 can be reopened.");

    /// <summary>No receipt is attached to this F24.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException NoReceipt() => new(NoReceiptCode, "quietanza", "No receipt is attached to this F24.");

    /// <summary>A debit bank account is required.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException BankAccountRequired() => new(BankAccountRequiredCode, "bank_account_id", "A debit bank account is required.");

    /// <summary>The new amount is below what has already been compensated.</summary>
    /// <param name="used">The compensated amount.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException CreditBelowUsed(string used) =>
        new(CreditBelowUsedCode, "available_amount", $"The available amount cannot be lower than the {used} already compensated.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["used"] = used });
}

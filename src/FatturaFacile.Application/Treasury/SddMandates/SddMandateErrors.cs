// <copyright file="SddMandateErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Treasury.SddMandates;

/// <summary>The errors of the SDD mandates.</summary>
public static class SddMandateErrors
{
    /// <summary>The code of NotFound.</summary>
    public const string NotFoundCode = "treasury_sdd_mandate_not_found";

    /// <summary>The code of ReferenceTaken.</summary>
    public const string ReferenceTakenCode = "treasury_sdd_reference_taken";

    /// <summary>The code of IbanInvalid.</summary>
    public const string IbanInvalidCode = "treasury_sdd_iban_invalid";

    /// <summary>The code of NotActive.</summary>
    public const string NotActiveCode = "treasury_sdd_not_active";

    /// <summary>The code of NotSuspended.</summary>
    public const string NotSuspendedCode = "treasury_sdd_not_suspended";

    /// <summary>The code of NotInForce.</summary>
    public const string NotInForceCode = "treasury_sdd_not_in_force";

    /// <summary>No signed document is attached.</summary>
    public const string NoDocumentCode = "treasury_sdd_no_document";

    /// <summary>The SDD mandate does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException NotFound() => new(NotFoundCode, "The SDD mandate does not exist.", parameters: null);

    /// <summary>The mandate reference is already used.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException ReferenceTaken() => new(ReferenceTakenCode, "mandate_reference", "The mandate reference is already used.");

    /// <summary>The debtor IBAN is not valid.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException IbanInvalid() => new(IbanInvalidCode, "debtor_iban", "The debtor IBAN is not valid.");

    /// <summary>Only an active mandate can be suspended.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException NotActive() => new(NotActiveCode, "status", "Only an active mandate can be suspended.");

    /// <summary>Only a suspended mandate can be reactivated.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException NotSuspended() => new(NotSuspendedCode, "status", "Only a suspended mandate can be reactivated.");

    /// <summary>The mandate is revoked or expired.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException NotInForce() => new(NotInForceCode, "status", "The mandate is revoked or expired.");

    /// <summary>No signed document is attached.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException NoDocument() => new(NoDocumentCode, "document", "No document is attached to the mandate.");
}

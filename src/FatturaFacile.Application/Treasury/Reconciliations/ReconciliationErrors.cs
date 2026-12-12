// <copyright file="ReconciliationErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Treasury.Reconciliations;

/// <summary>
/// The business errors of the bank reconciliations, worded like the Laravel "BankReconciliationService" exceptions.
/// </summary>
public static class ReconciliationErrors
{
    /// <summary>The code of a missing reconciliation.</summary>
    public const string ReconciliationNotFoundCode = "treasury_reconciliation_not_found";

    /// <summary>The code of a missing statement.</summary>
    public const string StatementNotFoundCode = "treasury_statement_not_found";

    /// <summary>The code of a missing statement line.</summary>
    public const string LineNotFoundCode = "treasury_statement_line_not_found";

    /// <summary>The code of the match of a line that is reconciled already.</summary>
    public const string LineAlreadyReconciledCode = "treasury_statement_line_already_reconciled";

    /// <summary>The code of a statement that is not filed under a bank account.</summary>
    public const string StatementWithoutAccountCode = "treasury_statement_without_account";

    /// <summary>The reconciliation does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException ReconciliationNotFound() => new(ReconciliationNotFoundCode, "The bank reconciliation does not exist.", parameters: null);

    /// <summary>The statement does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException StatementNotFound() => new(StatementNotFoundCode, "The bank statement does not exist.", parameters: null);

    /// <summary>The statement line does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException LineNotFound() => new(LineNotFoundCode, "The bank statement line does not exist.", parameters: null);

    /// <summary>The line is matched already.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException LineAlreadyReconciled() =>
        new(LineAlreadyReconciledCode, "line", "The statement line is already reconciled.");

    /// <summary>The IBAN of the statement belongs to no bank account of the company, so it cannot be reconciled.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException StatementWithoutAccount() =>
        new(StatementWithoutAccountCode, "bank_statement_id", "The statement is not filed under a bank account of the company.");
}

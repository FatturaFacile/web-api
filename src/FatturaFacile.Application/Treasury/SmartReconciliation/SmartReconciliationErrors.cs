// <copyright file="SmartReconciliationErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Treasury.SmartReconciliation;

/// <summary>The refusals of the smart reconciliation.</summary>
public static class SmartReconciliationErrors
{
    /// <summary>The code of an unknown proposal.</summary>
    public const string ProposalNotFoundCode = "treasury_smart_proposal_not_found";

    /// <summary>The code of an unknown statement line.</summary>
    public const string LineNotFoundCode = "treasury_smart_line_not_found";

    /// <summary>The code of an unknown statement.</summary>
    public const string StatementNotFoundCode = "treasury_smart_statement_not_found";

    /// <summary>The code of a proposal that is not pending.</summary>
    public const string NotPendingCode = "treasury_smart_proposal_not_pending";

    /// <summary>The code of a line that is already reconciled.</summary>
    public const string LineReconciledCode = "treasury_smart_line_reconciled";

    /// <summary>The code of a proposal that no longer fits the document.</summary>
    public const string StaleCode = "treasury_smart_proposal_stale";

    /// <summary>Builds the refusal of an unknown proposal.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException ProposalNotFound() => new(ProposalNotFoundCode, "The proposal does not exist.", parameters: null);

    /// <summary>Builds the refusal of an unknown line.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException LineNotFound() => new(LineNotFoundCode, "The statement line does not exist.", parameters: null);

    /// <summary>Builds the refusal of an unknown statement.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException StatementNotFound() => new(StatementNotFoundCode, "The bank statement does not exist.", parameters: null);

    /// <summary>Builds the refusal of a decided proposal.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException NotPending() => new(NotPendingCode, "proposal", "The proposal is no longer pending.");

    /// <summary>Builds the refusal of a reconciled line.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException LineReconciled() => new(LineReconciledCode, "line", "The line is already reconciled.");

    /// <summary>Builds the refusal of a proposal whose document changed.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException Stale() => new(StaleCode, "proposal", "The document changed since the proposal was made: refresh the line.");
}

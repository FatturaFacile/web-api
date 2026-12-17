// <copyright file="PlmErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Plm.Common;

/// <summary>The errors of product lifecycle management (Laravel "plm_errors").</summary>
public static class PlmErrors
{
    /// <summary>The revision does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException RevisionNotFound() => new("plm_revision_not_found", "Item revision not found.", parameters: null);

    /// <summary>The label is taken.</summary>
    /// <param name="revision">The label.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException RevisionExists(string revision) =>
        new(
            "plm_revision_exists",
            "revision",
            $"The revision {revision} already exists for this item.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["revision"] = revision });

    /// <summary>The item already has a released revision.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ChangeOrderRequired() =>
        new("plm_change_order_required", "revision", "The item already has a released revision: release the new one by implementing a change order.");

    /// <summary>Only released revisions can be retired.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException RevisionNotReleased() =>
        new("plm_revision_not_released", "revision", "Only a released revision can be made obsolete.");

    /// <summary>Only drafts can be changed or released.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException RevisionNotDraft() =>
        new("plm_revision_not_draft", "revision", "Only a draft revision can be changed or released.");

    /// <summary>A new revision starts as a draft.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException InvalidInitialState() =>
        new("plm_revision_invalid_initial_state", "lifecycle_state", "A new revision cannot be created directly as released or obsolete.");

    /// <summary>The lifecycle move is not allowed.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException InvalidTransition() =>
        new("plm_revision_invalid_transition", "lifecycle_state", "Invalid revision lifecycle state transition.");

    /// <summary>The comparison needs two bills of materials.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException BomsRequired() =>
        new("plm_diff_boms_required", "bom_diff", "Select two valid revisions or BOMs to compare.");

    /// <summary>The compliance strategy does not exist.</summary>
    /// <param name="code">The requested code.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException UnknownStrategy(string code) =>
        new(
            "plm_unknown_strategy",
            "strategy_code",
            $"Unsupported PLM compliance strategy {code}.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["code"] = code });
}

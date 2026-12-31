// <copyright file="IntercompanyErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Refusals of the intercompany module. The codes are the ones the frontend translates as "intercompany.error.&lt;code&gt;".
/// </summary>
public static class IntercompanyErrors
{
    /// <summary>A record that does not exist for the active tenant.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException Missing() => new("not_found", "The record does not exist.", parameters: null);

    /// <summary>A user without access to every entity of the group.</summary>
    /// <returns>The exception (403).</returns>
    public static ForbiddenAccessException Forbidden() => new("forbidden", "You do not have access to every entity of this consolidation group.");

    /// <summary>An entity outside the group.</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException EntityNotInGroup() => new("entity_not_in_group", "The entity does not belong to the consolidation group.");

    /// <summary>A party link that is already there.</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException PartyLinkExists() => new("party_link_exists", "The party link already exists.");

    /// <summary>A rate for the group currency.</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException RateGroupCurrency() => new("rate_group_currency", "The group currency needs no rate.");

    /// <summary>A rate that is not positive.</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException RateInvalid() => new("rate_invalid", "The rate must be greater than zero.");

    /// <summary>A mirror whose source is gone.</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException SourceMissing() => new("source_missing", "The source document no longer exists.");

    /// <summary>A mirror with no supplier contact.</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException PartyLinkMissing() => new("party_link_missing", "The counterparty has no supplier contact for the issuing entity: add the party link.");

    /// <summary>A confirmation of something that is not a draft mirror.</summary>
    /// <returns>The exception (409).</returns>
    public static ConflictException MirrorNotDraft() => new("mirror_not_draft", "Only a draft mirror can be confirmed.");

    /// <summary>A change based on an old version.</summary>
    /// <returns>The exception (409).</returns>
    public static ConflictException StaleVersion() => new("stale_version", "The transaction was changed by someone else: reload it and try again.");

    /// <summary>A change of a locked or posted consolidation run.</summary>
    /// <returns>The exception (409).</returns>
    public static ConflictException RunLocked() => new("run_locked", "The consolidation is locked: reopen it with a reason before changing it.");

    /// <summary>A reopening of a run that is not locked.</summary>
    /// <returns>The exception (409).</returns>
    public static ConflictException RunNotLocked() => new("run_not_locked", "Only a locked or posted consolidation can be reopened.");

    /// <summary>A status change that is not allowed.</summary>
    /// <param name="from">The current status.</param>
    /// <param name="to">The requested status.</param>
    /// <returns>The exception (409).</returns>
    public static ConflictException IllegalTransition(string from, string to) => new("illegal_transition", $"The consolidation cannot move from {from} to {to}.");

    /// <summary>A review of a run whose inputs are not the ones it was made from.</summary>
    /// <returns>The exception (409).</returns>
    public static ConflictException InputsChanged() => new("inputs_changed", "The ledgers, exchange rates or group configuration changed since this run: create a new one.");

    /// <summary>A fiscal period that is not one of the parent entity.</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException PeriodInvalid() => new("period_invalid", "The fiscal period must belong to the parent entity of the group.");

    /// <summary>A manual adjustment line without exactly one amount.</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException AdjustmentLineInvalid() => new("adjustment_line_invalid", "Every line has either a debit or a credit amount.");

    /// <summary>A manual adjustment whose debits and credits differ.</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException AdjustmentUnbalanced() => new("adjustment_unbalanced", "The adjustment does not balance: debits and credits must be equal.");

    /// <summary>A void of a voided adjustment.</summary>
    /// <returns>The exception (409).</returns>
    public static ConflictException AdjustmentVoid() => new("adjustment_void", "The adjustment is already void.");

    /// <summary>A netting of an entity with itself.</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException SameEntity() => new("same_entity", "Netting needs two different entities.");

    /// <summary>A netting in a group that has it off.</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException NettingDisabled() => new("netting_disabled", "Netting is not enabled for this group.");

    /// <summary>A change of a netting that is not a draft.</summary>
    /// <returns>The exception (409).</returns>
    public static ConflictException NettingNotDraft() => new("netting_not_draft", "Only a draft netting can be confirmed or cancelled.");

    /// <summary>A payment sync with no mirror.</summary>
    /// <returns>The exception (409).</returns>
    public static ConflictException MirrorNotAvailable() => new("mirror_not_available", "The mirror document does not exist or was reversed: there is nothing to synchronise.");

    /// <summary>A match with a document that is not in the books of the second entity.</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException CounterpartMissing() => new("counterpart_missing", "The counterpart document does not exist in the books of the second entity.");

    /// <summary>A match with a document that is already matched.</summary>
    /// <returns>The exception (409).</returns>
    public static ConflictException CounterpartTaken() => new("counterpart_taken", "The counterpart document is already matched in this batch.");

    /// <summary>A change of a closed item.</summary>
    /// <returns>The exception (409).</returns>
    public static ConflictException ItemClosed() => new("item_closed", "The item is already closed.");

    /// <summary>A match of an item that has no issued document.</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException ItemWithoutSource() => new("item_without_source", "The item has no issued document: match the item of the issued document instead.");

    /// <summary>A conversion with no published rate.</summary>
    /// <param name="message">Which rate is missing.</param>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException RateMissing(string message) => new("rate_missing", message);
}

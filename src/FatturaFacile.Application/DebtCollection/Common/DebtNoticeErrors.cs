// <copyright file="DebtNoticeErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.DebtCollection.Common;

/// <summary>The errors of the notices, proposals, texts and batches of the dunning module.</summary>
public static class DebtNoticeErrors
{
    /// <summary>The notice does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException NoticeNotFound() => new("debt_collection_notice_not_found", "The notice was not found.", parameters: null);

    /// <summary>The batch does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException BatchNotFound() => new("debt_collection_batch_not_found", "The batch was not found.", parameters: null);

    /// <summary>The text does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException TemplateNotFound() => new("debt_collection_template_not_found", "The notice text was not found.", parameters: null);

    /// <summary>No text is configured for a code.</summary>
    /// <param name="code">The code.</param>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException TemplateMissing(string code) =>
        new(
            "debt_collection_template_missing",
            "No text template [" + code + "] is configured.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["code"] = code });

    /// <summary>An item is not due for the dunning level.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException ItemNotProposable() =>
        new("debt_collection_item_not_proposable", "One or more items are not due for this dunning level.");

    /// <summary>The dunning level is not configured.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException InvalidLevel() => new("debt_collection_invalid_level", "The dunning level is not configured.");

    /// <summary>The notice was sent, so it cannot be cancelled.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException NoticeNotCancellable() =>
        new("debt_collection_notice_not_cancellable", "A notice that was sent cannot be cancelled.");

    /// <summary>The notice was already sent or cancelled.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException NoticeNotSendable() =>
        new("debt_collection_notice_not_sendable", "Only draft or failed notices can be sent.");

    /// <summary>The channel is not known.</summary>
    /// <param name="channel">The channel.</param>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException InvalidChannel(string channel) =>
        new(
            "debt_collection_invalid_channel",
            "Unknown channel [" + channel + "].",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["channel"] = channel });

    /// <summary>Some of the notices of a batch do not exist.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException NoticesNotFound() => new("debt_collection_notices_not_found", "Some notices were not found.");

    /// <summary>The batch has nothing to retry.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException BatchNotRetryable() => new("debt_collection_batch_not_retryable", "The batch has no failed notices.");

    /// <summary>Receipts exist only for notices sent by certified e-mail.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException ReceiptNotAllowed() =>
        new("debt_collection_receipt_not_allowed", "Receipts exist only for notices sent by PEC.");
}

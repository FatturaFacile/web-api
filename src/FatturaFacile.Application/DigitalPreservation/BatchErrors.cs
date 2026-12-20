// <copyright file="BatchErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>The errors of the digital preservation batches.</summary>
public static class BatchErrors
{
    /// <summary>Builds the error of a batch that does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException NotFound() =>
        new("preservation_batch_not_found", "Preservation batch not found.", parameters: null);

    /// <summary>Builds the error of a batch that is not a draft any more.</summary>
    /// <returns>The error.</returns>
    public static ConflictException NotDraft() =>
        new("preservation_batch_not_draft", "Only a draft batch can be sealed.");

    /// <summary>Builds the error of a batch that is not sealed yet.</summary>
    /// <returns>The error.</returns>
    public static ConflictException NotSealed() =>
        new("preservation_batch_not_sealed", "The batch is not sealed yet.");

    /// <summary>Builds the error of a batch that was dispatched already.</summary>
    /// <returns>The error.</returns>
    public static ConflictException AlreadyDispatched() =>
        new("preservation_batch_already_dispatched", "The batch was handed to the conservator already.");

    /// <summary>Builds the error of a conservator that refused or could not be reached.</summary>
    /// <returns>The error.</returns>
    public static ConflictException ConservatorFailed() =>
        new("preservation_conservator_failed", "The conservator could not be reached or refused the batch.");

    /// <summary>Builds the error of a period without documents.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException NothingToCollect() =>
        new("preservation_batch_nothing", "There are no documents to preserve in this period.");

    /// <summary>Builds the error of a class of documents the batches cannot collect yet.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException CategoryUnsupported() =>
        new("preservation_batch_category_unsupported", "Only the documents of the document manager can be collected into a batch.");

    /// <summary>Builds the error of a Swiss report asked of a batch under another regime.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException NotSwiss() =>
        new("preservation_batch_not_swiss", "The GeBueV manifest only exists for batches preserved under the Swiss regime.");
}

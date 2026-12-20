// <copyright file="FakeOcrConfirmationTarget.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.OcrExtraction;
using FatturaFacile.Domain.OcrExtraction;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>A module that turns confirmed expense receipts into an "expense" record.</summary>
public sealed class FakeOcrConfirmationTarget : IOcrConfirmationTarget
{
    /// <inheritdoc/>
    public bool Handles(string category) => string.Equals(category, OcrDocumentCategories.ExpenseReceipt, StringComparison.Ordinal);

    /// <inheritdoc/>
    public Task<OcrConfirmationResult> CreateAsync(OcrExtractionJob job, OcrReviewedDocument document, CancellationToken cancellationToken) =>
        Task.FromResult(new OcrConfirmationResult("expense", Guid.CreateVersion7()));
}

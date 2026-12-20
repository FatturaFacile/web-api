// <copyright file="IOcrConfirmationTarget.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.OcrExtraction;

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>Turns a confirmed document into the record of its module (a supplier invoice, an expense); a module registers one for the categories it handles.</summary>
public interface IOcrConfirmationTarget
{
    /// <summary>Tells whether the target handles a category.</summary>
    /// <param name="category">The category of the document, see <see cref="OcrDocumentCategories"/>.</param>
    /// <returns>True when the target creates the record of the category.</returns>
    public bool Handles(string category);

    /// <summary>Creates the record of a confirmed document.</summary>
    /// <param name="job">The job.</param>
    /// <param name="document">What the reviewer confirmed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The record that was created.</returns>
    public Task<OcrConfirmationResult> CreateAsync(OcrExtractionJob job, OcrReviewedDocument document, CancellationToken cancellationToken);
}

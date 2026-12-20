// <copyright file="OcrListings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.OcrExtraction;

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>The grid columns of the extraction jobs.</summary>
public static class OcrListings
{
    /// <summary>Gets the columns of the jobs.</summary>
    public static GridColumnMap<OcrExtractionJob> Jobs { get; } = new GridColumnMap<OcrExtractionJob>()
        .Add("id", x => x.Id)
        .Add("dms_document_id", x => x.DmsDocumentId)
        .Add("status", x => x.Status)
        .Add("source_channel", x => x.SourceChannel)
        .Add("document_category", x => x.DocumentCategory)
        .Add("extraction_method", x => x.ExtractionMethod)
        .Add("ocr_provider_used", x => x.OcrProviderUsed)
        .Add("overall_confidence_score", x => x.OverallConfidenceScore)
        .Add("vendor_id", x => x.VendorId)
        .Add("confirmed_at", x => x.ConfirmedAt)
        .Add("created_at", x => x.CreatedAt);
}

// <copyright file="DailySummaryPreviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Reports.DailySummary;

/// <summary>
/// The preview of the ERP daily summary: the two bodies of the mail and the structured data.
/// </summary>
/// <param name="Html">The HTML body.</param>
/// <param name="Text">The plain text body.</param>
/// <param name="Summary">The structured summary.</param>
public sealed record DailySummaryPreviewDto(string Html, string Text, DailySummaryDto Summary);

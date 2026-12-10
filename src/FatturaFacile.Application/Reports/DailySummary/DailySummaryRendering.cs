// <copyright file="DailySummaryRendering.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Reports.DailySummary;

/// <summary>
/// The two bodies of the daily summary mail.
/// </summary>
/// <param name="Html">The HTML body.</param>
/// <param name="Text">The plain text body.</param>
public sealed record DailySummaryRendering(string Html, string Text);

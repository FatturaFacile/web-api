// <copyright file="ChildcareDailyReportNoteDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Childcare;

/// <summary>A note shown to the family.</summary>
/// <param name="Category">The category.</param>
/// <param name="Body">The text.</param>
public sealed record ChildcareDailyReportNoteDto(string Category, string Body);

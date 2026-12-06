// <copyright file="ChartTemplateText.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Templates;

/// <summary>
/// The texts of a chart template in one language.
/// </summary>
/// <param name="Name">The name.</param>
/// <param name="Subtitle">The subtitle.</param>
/// <param name="StatutoryReference">The statutory reference.</param>
public sealed record ChartTemplateText(string? Name, string? Subtitle, string? StatutoryReference);

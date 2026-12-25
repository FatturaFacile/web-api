// <copyright file="SemanticDimension.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics.Semantic;

/// <summary>An allow-listed dimension of a dataset.</summary>
/// <param name="Key">The key; also the key of the value in a row.</param>
/// <param name="Label">The English label.</param>
/// <param name="Type">The type.</param>
/// <param name="LabelKey">The last part of the translation key of the label; the key when omitted.</param>
public sealed record SemanticDimension(string Key, string Label, string Type = SemanticFieldTypes.Text, string? LabelKey = null);

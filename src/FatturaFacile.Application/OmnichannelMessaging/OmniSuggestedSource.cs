// <copyright file="OmniSuggestedSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>What suggested values are built from.</summary>
/// <param name="Schema">The placeholders of a template.</param>
/// <param name="Entity">The record.</param>
public sealed record OmniSuggestedSource(IReadOnlyList<OmniPlaceholder> Schema, OmniEntity Entity);

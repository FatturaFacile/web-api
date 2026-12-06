// <copyright file="RopaCatalogueDocument.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Privacy.Governance.Ropa;

/// <summary>
/// The content of the default template catalogue.
/// </summary>
/// <param name="Templates">The default processing activities.</param>
/// <param name="RetentionRules">The default retention rules.</param>
public sealed record RopaCatalogueDocument(IReadOnlyList<RopaTemplate> Templates, IReadOnlyList<RetentionRuleTemplate> RetentionRules);

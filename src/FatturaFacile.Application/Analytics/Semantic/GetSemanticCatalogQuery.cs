// <copyright file="GetSemanticCatalogQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Analytics.Semantic;

/// <summary>The datasets the caller may read and the options of the designer.</summary>
public sealed record GetSemanticCatalogQuery : IQuery<SemanticCatalogDto>;

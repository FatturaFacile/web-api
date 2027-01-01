// <copyright file="CrmCatalogPipeline.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Pipelines;

/// <summary>An entry of the standard sales catalog.</summary>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="Market">The market.</param>
/// <param name="Sequence">The sequence.</param>
/// <param name="StagePrefix">The stage prefix.</param>
/// <param name="Translations">The translations.</param>
public sealed record CrmCatalogPipeline(string Code, string Name, string Market, int Sequence, string StagePrefix, string Translations);

// <copyright file="CrmCatalogLossReason.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Pipelines;

/// <summary>An entry of the standard sales catalog.</summary>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="Sequence">The sequence.</param>
/// <param name="RequiresCompetitor">The requires competitor.</param>
/// <param name="Translations">The translations.</param>
public sealed record CrmCatalogLossReason(string Code, string Name, int Sequence, bool RequiresCompetitor, string Translations);

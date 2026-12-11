// <copyright file="PreviewContractTemplateQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ContractAuthoring.Templates;

/// <summary>
/// Assembles the text of an active template with the given values without storing anything.
/// </summary>
/// <param name="Id">The template.</param>
/// <param name="Variables">The values of the template variables by name; each is a string, a number, a boolean or null.</param>
/// <param name="IncludeOptional">The template clauses to keep although they are optional.</param>
/// <param name="FallbackRanks">The rank (1 to 50) of the fallback wording to use, by clause.</param>
public sealed record PreviewContractTemplateQuery(
    Guid Id,
    IReadOnlyDictionary<string, JsonElement>? Variables,
    IReadOnlyList<Guid>? IncludeOptional,
    IReadOnlyDictionary<Guid, int>? FallbackRanks) : IQuery<ContractTemplatePreviewDto>;

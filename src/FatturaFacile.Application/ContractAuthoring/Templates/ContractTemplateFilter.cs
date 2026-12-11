// <copyright file="ContractTemplateFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ContractAuthoring.Templates;

/// <summary>
/// The filters of the contract template list.
/// </summary>
/// <param name="Status">The state to keep, or null.</param>
/// <param name="ContractKind">The kind of contract to keep, or null.</param>
public sealed record ContractTemplateFilter(string? Status, string? ContractKind);

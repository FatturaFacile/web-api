// <copyright file="ProviderOptionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiGovernance.Options;

/// <summary>
/// A model provider of the sovereign router.
/// </summary>
/// <param name="Value">The provider.</param>
/// <param name="IsLocal">Whether the models run on the infrastructure of the company.</param>
/// <param name="DefaultRegion">The region the provider runs in unless the rule says otherwise.</param>
public sealed record ProviderOptionDto(string Value, bool IsLocal, string DefaultRegion);

// <copyright file="RoutingPoliciesOverviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiOrchestrator.Policies;

/// <summary>
/// The policies of the company and the lists the console fills its forms from; the policies are the data of the answer, the rest its meta.
/// </summary>
/// <param name="Policies">The stored policies.</param>
/// <param name="Capabilities">Every capability.</param>
/// <param name="MissingCapabilities">The capabilities without a policy.</param>
/// <param name="Providers">The provider catalogue.</param>
/// <param name="ResidencyModes">Every data residency mode.</param>
/// <param name="Currencies">Every budget currency.</param>
public sealed record RoutingPoliciesOverviewDto(
    IReadOnlyList<RoutingPolicyDto> Policies,
    IReadOnlyList<string> Capabilities,
    IReadOnlyList<string> MissingCapabilities,
    IReadOnlyList<ProviderCatalogEntryDto> Providers,
    IReadOnlyList<string> ResidencyModes,
    IReadOnlyList<string> Currencies);

// <copyright file="ListRoutingPoliciesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AiGovernance.RoutingPolicies;

/// <summary>
/// Lists the routing rules by data sensitivity class and feature (Laravel "RoutingPolicyController@index"). A company that never
/// opened the settings gets the baseline rules first.
/// </summary>
/// <param name="DataSensitivityClass">Only the rules of this class.</param>
/// <param name="FeatureModule">Only the rules written for this feature.</param>
/// <param name="IsActive">"true" for the rules in force, "false" for the others.</param>
public sealed record ListRoutingPoliciesQuery(string? DataSensitivityClass, string? FeatureModule, string? IsActive) : IQuery<IReadOnlyList<RoutingPolicyDto>>;

// <copyright file="PrivacyRetentionPoliciesDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Privacy.Compliance.Retention;

/// <summary>
/// The retention policies of the company and the tables that can have one.
/// </summary>
/// <param name="Policies">The policies, by table key.</param>
/// <param name="AvailableTables">The tables that can have a policy.</param>
public sealed record PrivacyRetentionPoliciesDto(IReadOnlyList<PrivacyRetentionPolicyDto> Policies, IReadOnlyList<PrivacyAvailableTableDto> AvailableTables);

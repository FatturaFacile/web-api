// <copyright file="PrivacySuggestionPolicyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Privacy.Compliance.Retention;

/// <summary>
/// The policy a company already has for a suggested table.
/// </summary>
/// <param name="RetentionDays">The days after which a row is anonymised.</param>
/// <param name="IsActive">Whether the policy runs.</param>
public sealed record PrivacySuggestionPolicyDto(int RetentionDays, bool IsActive);

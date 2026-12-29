// <copyright file="ChildcareSubsidyRuleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Childcare;

/// <summary>A cantonal subsidy rule.</summary>
/// <param name="Id">The rule.</param>
/// <param name="Canton">The canton.</param>
/// <param name="Name">The name.</param>
/// <param name="Method">The method.</param>
/// <param name="Parameters">The parameters of the method.</param>
/// <param name="ValidFrom">First day.</param>
/// <param name="ValidTo">Last day.</param>
/// <param name="SourceReference">The official source.</param>
/// <param name="VerifiedAt">When it was verified; null while it is not applied.</param>
/// <param name="VerifiedBy">Who verified it.</param>
/// <param name="CreatedAt">When it was entered.</param>
/// <param name="UpdatedAt">When it was changed.</param>
public sealed record ChildcareSubsidyRuleDto(
    Guid Id,
    string Canton,
    string Name,
    string Method,
    JsonElement Parameters,
    DateOnly ValidFrom,
    DateOnly? ValidTo,
    string? SourceReference,
    DateTime? VerifiedAt,
    Guid? VerifiedBy,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);

// <copyright file="FeeMemberDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.FeeAssignments;

/// <summary>The person who owes a fee.</summary>
/// <param name="Id">The member.</param>
/// <param name="ContactId">The contact.</param>
/// <param name="Name">The name.</param>
public sealed record FeeMemberDto(
    Guid Id,
    Guid ContactId,
    string Name);
